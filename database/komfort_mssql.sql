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


INSERT INTO product_type (product_type_name, product_type_coefficient) VALUES (N'Гостиные', 3.5);
INSERT INTO product_type (product_type_name, product_type_coefficient) VALUES (N'Прихожие', 5.6);
INSERT INTO product_type (product_type_name, product_type_coefficient) VALUES (N'Мягкая мебель', 3);
INSERT INTO product_type (product_type_name, product_type_coefficient) VALUES (N'Кровати', 4.7);
INSERT INTO product_type (product_type_name, product_type_coefficient) VALUES (N'Шкафы', 1.5);
INSERT INTO product_type (product_type_name, product_type_coefficient) VALUES (N'Комоды', 2.3);
INSERT INTO material_type (material_type_name, material_loss_percent) VALUES (N'Мебельный щит из массива дерева', 0.008);
INSERT INTO material_type (material_type_name, material_loss_percent) VALUES (N'Ламинированное ДСП', 0.007);
INSERT INTO material_type (material_type_name, material_loss_percent) VALUES (N'Фанера', 0.0055);
INSERT INTO material_type (material_type_name, material_loss_percent) VALUES (N'МДФ', 0.003);
INSERT INTO workshop_type (workshop_type_name) VALUES (N'Проектирование');
INSERT INTO workshop_type (workshop_type_name) VALUES (N'Обработка');
INSERT INTO workshop_type (workshop_type_name) VALUES (N'Сушка');
INSERT INTO workshop_type (workshop_type_name) VALUES (N'Сборка');
INSERT INTO workshop (workshop_name, workshop_type_id, workshop_staff_count) VALUES (N'Проектный', 1, 4);
INSERT INTO workshop (workshop_name, workshop_type_id, workshop_staff_count) VALUES (N'Расчетный', 1, 5);
INSERT INTO workshop (workshop_name, workshop_type_id, workshop_staff_count) VALUES (N'Раскроя', 2, 5);
INSERT INTO workshop (workshop_name, workshop_type_id, workshop_staff_count) VALUES (N'Обработки', 2, 6);
INSERT INTO workshop (workshop_name, workshop_type_id, workshop_staff_count) VALUES (N'Сушильный', 3, 3);
INSERT INTO workshop (workshop_name, workshop_type_id, workshop_staff_count) VALUES (N'Покраски', 2, 5);
INSERT INTO workshop (workshop_name, workshop_type_id, workshop_staff_count) VALUES (N'Столярный', 2, 7);
INSERT INTO workshop (workshop_name, workshop_type_id, workshop_staff_count) VALUES (N'Изготовления изделий из искусственного камня и композитных материалов', 2, 3);
INSERT INTO workshop (workshop_name, workshop_type_id, workshop_staff_count) VALUES (N'Изготовления мягкой мебели', 2, 5);
INSERT INTO workshop (workshop_name, workshop_type_id, workshop_staff_count) VALUES (N'Монтажа стеклянных, зеркальных вставок и других изделий', 4, 2);
INSERT INTO workshop (workshop_name, workshop_type_id, workshop_staff_count) VALUES (N'Сборки', 4, 6);
INSERT INTO workshop (workshop_name, workshop_type_id, workshop_staff_count) VALUES (N'Упаковки', 4, 4);
INSERT INTO product (product_article, product_name, product_type_id, material_type_id, product_min_partner_price) VALUES (1549922, N'Комплект мебели для гостиной Ольха горная', 1, 1, 160507);
INSERT INTO product (product_article, product_name, product_type_id, material_type_id, product_min_partner_price) VALUES (1018556, N'Стенка для гостиной Вишня темная', 1, 1, 216907);
INSERT INTO product (product_article, product_name, product_type_id, material_type_id, product_min_partner_price) VALUES (3028272, N'Прихожая Венге Винтаж', 2, 2, 24970);
INSERT INTO product (product_article, product_name, product_type_id, material_type_id, product_min_partner_price) VALUES (3029272, N'Тумба с вешалкой Дуб натуральный', 2, 2, 18206);
INSERT INTO product (product_article, product_name, product_type_id, material_type_id, product_min_partner_price) VALUES (3028248, N'Прихожая-комплект Дуб темный', 2, 1, 177509);
INSERT INTO product (product_article, product_name, product_type_id, material_type_id, product_min_partner_price) VALUES (7118827, N'Диван-кровать угловой Книжка', 3, 1, 85900);
INSERT INTO product (product_article, product_name, product_type_id, material_type_id, product_min_partner_price) VALUES (7137981, N'Диван модульный Телескоп', 3, 1, 75900);
INSERT INTO product (product_article, product_name, product_type_id, material_type_id, product_min_partner_price) VALUES (7029787, N'Диван-кровать Соло', 3, 1, 120345);
INSERT INTO product (product_article, product_name, product_type_id, material_type_id, product_min_partner_price) VALUES (7758953, N'Детский диван Выкатной', 3, 3, 25990);
INSERT INTO product (product_article, product_name, product_type_id, material_type_id, product_min_partner_price) VALUES (6026662, N'Кровать с подъемным механизмом с матрасом 1600х2000 Венге', 4, 1, 69500);
INSERT INTO product (product_article, product_name, product_type_id, material_type_id, product_min_partner_price) VALUES (6159043, N'Кровать с матрасом 90х2000 Венге', 4, 2, 55600);
INSERT INTO product (product_article, product_name, product_type_id, material_type_id, product_min_partner_price) VALUES (6588376, N'Кровать универсальная Дуб натуральный', 4, 2, 37900);
INSERT INTO product (product_article, product_name, product_type_id, material_type_id, product_min_partner_price) VALUES (6758375, N'Кровать с ящиками Ясень белый', 4, 3, 46750);
INSERT INTO product (product_article, product_name, product_type_id, material_type_id, product_min_partner_price) VALUES (2759324, N'Шкаф-купе 3-х дверный Сосна белая', 5, 2, 131560);
INSERT INTO product (product_article, product_name, product_type_id, material_type_id, product_min_partner_price) VALUES (2118827, N'Стеллаж Бук натуральный', 5, 1, 38700);
INSERT INTO product (product_article, product_name, product_type_id, material_type_id, product_min_partner_price) VALUES (2559898, N'Шкаф 4 дверный с ящиками Ясень серый', 5, 3, 160151);
INSERT INTO product (product_article, product_name, product_type_id, material_type_id, product_min_partner_price) VALUES (2259474, N'Шкаф-пенал Береза белый', 5, 3, 40500);
INSERT INTO product (product_article, product_name, product_type_id, material_type_id, product_min_partner_price) VALUES (4115947, N'Комод 6 ящиков Вишня светлая', 6, 1, 61235);
INSERT INTO product (product_article, product_name, product_type_id, material_type_id, product_min_partner_price) VALUES (4033136, N'Комод 4 ящика Вишня светлая', 6, 1, 41200);
INSERT INTO product (product_article, product_name, product_type_id, material_type_id, product_min_partner_price) VALUES (4028048, N'Тумба под ТВ', 6, 4, 12350);
INSERT INTO product_workshop (product_id, workshop_id, production_hours) VALUES (10, 8, 2);
INSERT INTO product_workshop (product_id, workshop_id, production_hours) VALUES (20, 8, 2.7);
INSERT INTO product_workshop (product_id, workshop_id, production_hours) VALUES (6, 9, 4.2);
INSERT INTO product_workshop (product_id, workshop_id, production_hours) VALUES (7, 9, 4.5);
INSERT INTO product_workshop (product_id, workshop_id, production_hours) VALUES (8, 9, 4.7);
INSERT INTO product_workshop (product_id, workshop_id, production_hours) VALUES (9, 9, 4);
INSERT INTO product_workshop (product_id, workshop_id, production_hours) VALUES (11, 9, 5.5);
INSERT INTO product_workshop (product_id, workshop_id, production_hours) VALUES (2, 10, 0.3);
INSERT INTO product_workshop (product_id, workshop_id, production_hours) VALUES (3, 10, 0.5);
INSERT INTO product_workshop (product_id, workshop_id, production_hours) VALUES (5, 10, 0.3);
INSERT INTO product_workshop (product_id, workshop_id, production_hours) VALUES (10, 10, 0.5);
INSERT INTO product_workshop (product_id, workshop_id, production_hours) VALUES (14, 10, 0.5);
INSERT INTO product_workshop (product_id, workshop_id, production_hours) VALUES (20, 10, 1);
INSERT INTO product_workshop (product_id, workshop_id, production_hours) VALUES (1, 4, 0.5);
INSERT INTO product_workshop (product_id, workshop_id, production_hours) VALUES (2, 4, 0.3);
INSERT INTO product_workshop (product_id, workshop_id, production_hours) VALUES (3, 4, 0.5);
INSERT INTO product_workshop (product_id, workshop_id, production_hours) VALUES (4, 4, 0.5);
INSERT INTO product_workshop (product_id, workshop_id, production_hours) VALUES (5, 4, 0.5);
INSERT INTO product_workshop (product_id, workshop_id, production_hours) VALUES (6, 4, 0.5);
INSERT INTO product_workshop (product_id, workshop_id, production_hours) VALUES (7, 4, 0.5);
INSERT INTO product_workshop (product_id, workshop_id, production_hours) VALUES (8, 4, 0.5);
INSERT INTO product_workshop (product_id, workshop_id, production_hours) VALUES (9, 4, 0.3);
INSERT INTO product_workshop (product_id, workshop_id, production_hours) VALUES (10, 4, 0.6);
INSERT INTO product_workshop (product_id, workshop_id, production_hours) VALUES (11, 4, 1);
INSERT INTO product_workshop (product_id, workshop_id, production_hours) VALUES (12, 4, 0.8);
INSERT INTO product_workshop (product_id, workshop_id, production_hours) VALUES (13, 4, 2);
INSERT INTO product_workshop (product_id, workshop_id, production_hours) VALUES (14, 4, 0.5);
INSERT INTO product_workshop (product_id, workshop_id, production_hours) VALUES (15, 4, 0.3);
INSERT INTO product_workshop (product_id, workshop_id, production_hours) VALUES (16, 4, 1.5);
INSERT INTO product_workshop (product_id, workshop_id, production_hours) VALUES (17, 4, 1);
INSERT INTO product_workshop (product_id, workshop_id, production_hours) VALUES (18, 4, 0.5);
INSERT INTO product_workshop (product_id, workshop_id, production_hours) VALUES (19, 4, 0.4);
INSERT INTO product_workshop (product_id, workshop_id, production_hours) VALUES (20, 4, 0.5);
INSERT INTO product_workshop (product_id, workshop_id, production_hours) VALUES (1, 6, 0.3);
INSERT INTO product_workshop (product_id, workshop_id, production_hours) VALUES (2, 6, 0.4);
INSERT INTO product_workshop (product_id, workshop_id, production_hours) VALUES (5, 6, 0.5);
INSERT INTO product_workshop (product_id, workshop_id, production_hours) VALUES (6, 6, 0.5);
INSERT INTO product_workshop (product_id, workshop_id, production_hours) VALUES (7, 6, 1);
INSERT INTO product_workshop (product_id, workshop_id, production_hours) VALUES (8, 6, 0.5);
INSERT INTO product_workshop (product_id, workshop_id, production_hours) VALUES (9, 6, 0.5);
INSERT INTO product_workshop (product_id, workshop_id, production_hours) VALUES (10, 6, 0.4);
INSERT INTO product_workshop (product_id, workshop_id, production_hours) VALUES (13, 6, 1.5);
INSERT INTO product_workshop (product_id, workshop_id, production_hours) VALUES (15, 6, 1);
INSERT INTO product_workshop (product_id, workshop_id, production_hours) VALUES (17, 6, 2.5);
INSERT INTO product_workshop (product_id, workshop_id, production_hours) VALUES (18, 6, 1);
INSERT INTO product_workshop (product_id, workshop_id, production_hours) VALUES (19, 6, 0.4);
INSERT INTO product_workshop (product_id, workshop_id, production_hours) VALUES (20, 6, 0.5);
INSERT INTO product_workshop (product_id, workshop_id, production_hours) VALUES (1, 1, 1);
INSERT INTO product_workshop (product_id, workshop_id, production_hours) VALUES (2, 1, 1);
INSERT INTO product_workshop (product_id, workshop_id, production_hours) VALUES (5, 1, 1.5);
INSERT INTO product_workshop (product_id, workshop_id, production_hours) VALUES (8, 1, 0.5);
INSERT INTO product_workshop (product_id, workshop_id, production_hours) VALUES (14, 1, 2);
INSERT INTO product_workshop (product_id, workshop_id, production_hours) VALUES (15, 1, 1);
INSERT INTO product_workshop (product_id, workshop_id, production_hours) VALUES (20, 1, 1);
INSERT INTO product_workshop (product_id, workshop_id, production_hours) VALUES (1, 3, 1);
INSERT INTO product_workshop (product_id, workshop_id, production_hours) VALUES (2, 3, 1);
INSERT INTO product_workshop (product_id, workshop_id, production_hours) VALUES (3, 3, 1);
INSERT INTO product_workshop (product_id, workshop_id, production_hours) VALUES (4, 3, 1);
INSERT INTO product_workshop (product_id, workshop_id, production_hours) VALUES (5, 3, 1);
INSERT INTO product_workshop (product_id, workshop_id, production_hours) VALUES (6, 3, 1);
INSERT INTO product_workshop (product_id, workshop_id, production_hours) VALUES (7, 3, 1);
INSERT INTO product_workshop (product_id, workshop_id, production_hours) VALUES (8, 3, 0.5);
INSERT INTO product_workshop (product_id, workshop_id, production_hours) VALUES (9, 3, 0.7);
INSERT INTO product_workshop (product_id, workshop_id, production_hours) VALUES (10, 3, 1);
INSERT INTO product_workshop (product_id, workshop_id, production_hours) VALUES (11, 3, 1);
INSERT INTO product_workshop (product_id, workshop_id, production_hours) VALUES (12, 3, 1.1);
INSERT INTO product_workshop (product_id, workshop_id, production_hours) VALUES (13, 3, 2);
INSERT INTO product_workshop (product_id, workshop_id, production_hours) VALUES (14, 3, 1);
INSERT INTO product_workshop (product_id, workshop_id, production_hours) VALUES (15, 3, 1);
INSERT INTO product_workshop (product_id, workshop_id, production_hours) VALUES (16, 3, 1);
INSERT INTO product_workshop (product_id, workshop_id, production_hours) VALUES (17, 3, 1);
INSERT INTO product_workshop (product_id, workshop_id, production_hours) VALUES (18, 3, 1);
INSERT INTO product_workshop (product_id, workshop_id, production_hours) VALUES (19, 3, 1);
INSERT INTO product_workshop (product_id, workshop_id, production_hours) VALUES (20, 3, 0.6);
INSERT INTO product_workshop (product_id, workshop_id, production_hours) VALUES (1, 2, 0.4);
INSERT INTO product_workshop (product_id, workshop_id, production_hours) VALUES (2, 2, 1);
INSERT INTO product_workshop (product_id, workshop_id, production_hours) VALUES (5, 2, 0.5);
INSERT INTO product_workshop (product_id, workshop_id, production_hours) VALUES (8, 2, 0.5);
INSERT INTO product_workshop (product_id, workshop_id, production_hours) VALUES (14, 2, 1);
INSERT INTO product_workshop (product_id, workshop_id, production_hours) VALUES (15, 2, 0.7);
INSERT INTO product_workshop (product_id, workshop_id, production_hours) VALUES (20, 2, 0.4);
INSERT INTO product_workshop (product_id, workshop_id, production_hours) VALUES (2, 11, 1);
INSERT INTO product_workshop (product_id, workshop_id, production_hours) VALUES (3, 11, 1);
INSERT INTO product_workshop (product_id, workshop_id, production_hours) VALUES (5, 11, 0.5);
INSERT INTO product_workshop (product_id, workshop_id, production_hours) VALUES (6, 11, 0.5);
INSERT INTO product_workshop (product_id, workshop_id, production_hours) VALUES (7, 11, 0.3);
INSERT INTO product_workshop (product_id, workshop_id, production_hours) VALUES (12, 11, 0.8);
INSERT INTO product_workshop (product_id, workshop_id, production_hours) VALUES (13, 11, 0.3);
INSERT INTO product_workshop (product_id, workshop_id, production_hours) VALUES (14, 11, 1.5);
INSERT INTO product_workshop (product_id, workshop_id, production_hours) VALUES (15, 11, 0.3);
INSERT INTO product_workshop (product_id, workshop_id, production_hours) VALUES (16, 11, 2);
INSERT INTO product_workshop (product_id, workshop_id, production_hours) VALUES (18, 11, 0.3);
INSERT INTO product_workshop (product_id, workshop_id, production_hours) VALUES (20, 11, 1);
INSERT INTO product_workshop (product_id, workshop_id, production_hours) VALUES (1, 7, 1.5);
INSERT INTO product_workshop (product_id, workshop_id, production_hours) VALUES (2, 7, 1);
INSERT INTO product_workshop (product_id, workshop_id, production_hours) VALUES (5, 7, 1);
INSERT INTO product_workshop (product_id, workshop_id, production_hours) VALUES (7, 7, 0.5);
INSERT INTO product_workshop (product_id, workshop_id, production_hours) VALUES (8, 7, 0.5);
INSERT INTO product_workshop (product_id, workshop_id, production_hours) VALUES (9, 7, 1);
INSERT INTO product_workshop (product_id, workshop_id, production_hours) VALUES (15, 7, 0.5);
INSERT INTO product_workshop (product_id, workshop_id, production_hours) VALUES (16, 7, 1);
INSERT INTO product_workshop (product_id, workshop_id, production_hours) VALUES (17, 7, 3);
INSERT INTO product_workshop (product_id, workshop_id, production_hours) VALUES (18, 7, 2);
INSERT INTO product_workshop (product_id, workshop_id, production_hours) VALUES (19, 7, 2);
INSERT INTO product_workshop (product_id, workshop_id, production_hours) VALUES (1, 5, 2);
INSERT INTO product_workshop (product_id, workshop_id, production_hours) VALUES (2, 5, 2);
INSERT INTO product_workshop (product_id, workshop_id, production_hours) VALUES (5, 5, 2);
INSERT INTO product_workshop (product_id, workshop_id, production_hours) VALUES (6, 5, 2);
INSERT INTO product_workshop (product_id, workshop_id, production_hours) VALUES (7, 5, 2);
INSERT INTO product_workshop (product_id, workshop_id, production_hours) VALUES (15, 5, 2);
INSERT INTO product_workshop (product_id, workshop_id, production_hours) VALUES (18, 5, 2);
INSERT INTO product_workshop (product_id, workshop_id, production_hours) VALUES (19, 5, 2);
INSERT INTO product_workshop (product_id, workshop_id, production_hours) VALUES (1, 12, 0.3);
INSERT INTO product_workshop (product_id, workshop_id, production_hours) VALUES (4, 12, 0.5);
INSERT INTO product_workshop (product_id, workshop_id, production_hours) VALUES (5, 12, 0.2);
INSERT INTO product_workshop (product_id, workshop_id, production_hours) VALUES (6, 12, 0.3);
INSERT INTO product_workshop (product_id, workshop_id, production_hours) VALUES (7, 12, 0.2);
INSERT INTO product_workshop (product_id, workshop_id, production_hours) VALUES (8, 12, 0.3);
INSERT INTO product_workshop (product_id, workshop_id, production_hours) VALUES (9, 12, 0.5);
INSERT INTO product_workshop (product_id, workshop_id, production_hours) VALUES (10, 12, 0.5);
INSERT INTO product_workshop (product_id, workshop_id, production_hours) VALUES (11, 12, 0.5);
INSERT INTO product_workshop (product_id, workshop_id, production_hours) VALUES (12, 12, 0.3);
INSERT INTO product_workshop (product_id, workshop_id, production_hours) VALUES (13, 12, 0.2);
INSERT INTO product_workshop (product_id, workshop_id, production_hours) VALUES (14, 12, 0.5);
INSERT INTO product_workshop (product_id, workshop_id, production_hours) VALUES (15, 12, 0.2);
INSERT INTO product_workshop (product_id, workshop_id, production_hours) VALUES (16, 12, 0.5);
INSERT INTO product_workshop (product_id, workshop_id, production_hours) VALUES (17, 12, 0.5);
INSERT INTO product_workshop (product_id, workshop_id, production_hours) VALUES (18, 12, 0.2);
INSERT INTO product_workshop (product_id, workshop_id, production_hours) VALUES (19, 12, 0.2);
INSERT INTO product_workshop (product_id, workshop_id, production_hours) VALUES (20, 12, 0.3);
GO
