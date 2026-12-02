"""Готовит данные из import-файлов и формирует T-SQL скрипты.

komfort_tables.sql — таблицы и данные (встраивается в приложение, выполняется им автоматически);
komfort_mssql.sql  — то же самое плюс создание базы Komfort (для ручного запуска в SSMS).
"""
import os
import re

import openpyxl

BASE_DIR = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
IMPORT_DIR = os.path.join(BASE_DIR, "import_data")
FULL_SCRIPT_PATH = os.path.join(BASE_DIR, "database", "komfort_mssql.sql")
TABLES_SCRIPT_PATH = os.path.join(BASE_DIR, "database", "komfort_tables.sql")

CREATE_DATABASE_SCRIPT = """\
IF DB_ID(N'Komfort') IS NOT NULL
BEGIN
    ALTER DATABASE Komfort SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE Komfort;
END
GO
CREATE DATABASE Komfort;
GO
USE Komfort;
GO

"""

TABLES_SCRIPT = """\
CREATE TABLE product_type (
    product_type_id          INT IDENTITY(1,1) NOT NULL,
    product_type_name        NVARCHAR(100) NOT NULL,
    product_type_coefficient DECIMAL(6,2)  NOT NULL,
    CONSTRAINT PK_product_type PRIMARY KEY (product_type_id),
    CONSTRAINT UQ_product_type_name UNIQUE (product_type_name),
    CONSTRAINT CK_product_type_coefficient CHECK (product_type_coefficient > 0)
);

CREATE TABLE material_type (
    material_type_id      INT IDENTITY(1,1) NOT NULL,
    material_type_name    NVARCHAR(100) NOT NULL,
    material_loss_percent DECIMAL(6,4)  NOT NULL,
    CONSTRAINT PK_material_type PRIMARY KEY (material_type_id),
    CONSTRAINT UQ_material_type_name UNIQUE (material_type_name),
    CONSTRAINT CK_material_loss_percent CHECK (material_loss_percent >= 0)
);

CREATE TABLE workshop_type (
    workshop_type_id   INT IDENTITY(1,1) NOT NULL,
    workshop_type_name NVARCHAR(100) NOT NULL,
    CONSTRAINT PK_workshop_type PRIMARY KEY (workshop_type_id),
    CONSTRAINT UQ_workshop_type_name UNIQUE (workshop_type_name)
);

CREATE TABLE workshop (
    workshop_id          INT IDENTITY(1,1) NOT NULL,
    workshop_name        NVARCHAR(100) NOT NULL,
    workshop_type_id     INT NOT NULL,
    workshop_staff_count INT NOT NULL,
    CONSTRAINT PK_workshop PRIMARY KEY (workshop_id),
    CONSTRAINT UQ_workshop_name UNIQUE (workshop_name),
    CONSTRAINT FK_workshop_workshop_type FOREIGN KEY (workshop_type_id)
        REFERENCES workshop_type (workshop_type_id),
    CONSTRAINT CK_workshop_staff_count CHECK (workshop_staff_count > 0)
);

CREATE TABLE product (
    product_id                INT IDENTITY(1,1) NOT NULL,
    product_article           BIGINT         NOT NULL,
    product_name              NVARCHAR(200)  NOT NULL,
    product_type_id           INT            NOT NULL,
    material_type_id          INT            NOT NULL,
    product_min_partner_price DECIMAL(12,2)  NOT NULL,
    CONSTRAINT PK_product PRIMARY KEY (product_id),
    CONSTRAINT FK_product_product_type FOREIGN KEY (product_type_id)
        REFERENCES product_type (product_type_id),
    CONSTRAINT FK_product_material_type FOREIGN KEY (material_type_id)
        REFERENCES material_type (material_type_id),
    CONSTRAINT CK_product_min_partner_price CHECK (product_min_partner_price >= 0)
);

CREATE TABLE product_workshop (
    product_id       INT           NOT NULL,
    workshop_id      INT           NOT NULL,
    production_hours DECIMAL(6,2)  NOT NULL,
    CONSTRAINT PK_product_workshop PRIMARY KEY (product_id, workshop_id),
    CONSTRAINT FK_product_workshop_product FOREIGN KEY (product_id)
        REFERENCES product (product_id) ON DELETE CASCADE,
    CONSTRAINT FK_product_workshop_workshop FOREIGN KEY (workshop_id)
        REFERENCES workshop (workshop_id),
    CONSTRAINT CK_product_workshop_hours CHECK (production_hours >= 0)
);
GO

"""



def clean_text(value):
    """Убирает неразрывные и повторные пробелы, пробелы по краям."""
    return re.sub(r"\s+", " ", str(value).replace("\xa0", " ")).strip()


def read_rows(file_name):
    sheet = openpyxl.load_workbook(os.path.join(IMPORT_DIR, file_name)).active
    return [row for row in sheet.iter_rows(min_row=2, values_only=True) if row[0] is not None]


def literal(text):
    return "N'" + text.replace("'", "''") + "'"


def number(value):
    return repr(float(value)) if not float(value).is_integer() else str(int(value))


def main():
    out = [TABLES_SCRIPT]
    product_types = {}
    for index, (name, coefficient) in enumerate(read_rows("Product_type_import.xlsx"), 1):
        product_types[clean_text(name)] = index
        out.append(f"INSERT INTO product_type (product_type_name, product_type_coefficient) "
                   f"VALUES ({literal(clean_text(name))}, {number(coefficient)});")
    materials = {}
    for index, (name, loss) in enumerate(read_rows("Material_type_import.xlsx"), 1):
        materials[clean_text(name)] = index
        out.append(f"INSERT INTO material_type (material_type_name, material_loss_percent) "
                   f"VALUES ({literal(clean_text(name))}, {number(loss)});")
    workshop_types = {}
    workshops = {}
    workshop_rows = read_rows("Workshops_import.xlsx")
    for _, type_name, _ in workshop_rows:
        type_name = clean_text(type_name)
        if type_name not in workshop_types:
            workshop_types[type_name] = len(workshop_types) + 1
            out.append(f"INSERT INTO workshop_type (workshop_type_name) VALUES ({literal(type_name)});")
    for index, (name, type_name, staff) in enumerate(workshop_rows, 1):
        workshops[clean_text(name)] = index
        out.append(f"INSERT INTO workshop (workshop_name, workshop_type_id, workshop_staff_count) "
                   f"VALUES ({literal(clean_text(name))}, {workshop_types[clean_text(type_name)]}, {int(staff)});")
    products = {}
    for index, (type_name, name, article, price, material) in enumerate(read_rows("Products_import.xlsx"), 1):
        products[clean_text(name)] = index
        out.append(
            "INSERT INTO product (product_article, product_name, product_type_id, material_type_id, "
            f"product_min_partner_price) VALUES ({int(article)}, {literal(clean_text(name))}, "
            f"{product_types[clean_text(type_name)]}, {materials[clean_text(material)]}, {number(price)});")
    for product_name, workshop_name, hours in read_rows("Product_workshops_import.xlsx"):
        out.append(
            "INSERT INTO product_workshop (product_id, workshop_id, production_hours) VALUES "
            f"({products[clean_text(product_name)]}, {workshops[clean_text(workshop_name)]}, {number(hours)});")
    out.append("GO")
    tables_text = "\n".join(out) + "\n"
    with open(TABLES_SCRIPT_PATH, "w", encoding="utf-8") as script_file:
        script_file.write(tables_text)
    with open(FULL_SCRIPT_PATH, "w", encoding="utf-8-sig") as script_file:
        script_file.write(CREATE_DATABASE_SCRIPT + tables_text)
    print("Скрипты созданы")


if __name__ == "__main__":
    main()
