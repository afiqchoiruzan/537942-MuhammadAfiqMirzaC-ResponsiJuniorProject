DROP TABLE IF EXISTS developer CASCADE;
DROP TABLE IF EXISTS proyek CASCADE;
DROP TABLE IF EXISTS status CASCADE;
DROP SEQUENCE IF EXISTS dev_id_seq;

CREATE SEQUENCE dev_id_seq START 1;

CREATE TABLE proyek (
    id_proyek   VARCHAR(20) PRIMARY KEY,
    nama_proyek VARCHAR(50) NOT NULL,
    client      VARCHAR(50) NOT NULL,
    budget      NUMERIC(14, 2) NOT NULL DEFAULT 0
);

CREATE TABLE status (
    id_status   VARCHAR(20) PRIMARY KEY,
    nama_status VARCHAR(30) NOT NULL
);

CREATE TABLE developer (
    id_dev        VARCHAR(50) PRIMARY KEY DEFAULT 'DEV' || LPAD(nextval('dev_id_seq')::TEXT, 4, '0'),
    nama          VARCHAR(50) NOT NULL,
    id_proyek     VARCHAR(20) NOT NULL REFERENCES proyek(id_proyek) ON UPDATE CASCADE ON DELETE RESTRICT,
    id_status     VARCHAR(20) NOT NULL REFERENCES status(id_status) ON UPDATE CASCADE ON DELETE RESTRICT,
    fitur_selesai INT NOT NULL DEFAULT 0,
    jumlah_bug    INT NOT NULL DEFAULT 0,
    skor          NUMERIC(10, 2) NOT NULL DEFAULT 0,
    gaji          NUMERIC(14, 2) NOT NULL DEFAULT 0
);

INSERT INTO proyek (id_proyek, nama_proyek, client, budget) VALUES
    ('PRJ01', 'Sistem Parkir QR', 'Dinas Perhubungan', 15000000),
    ('PRJ02', 'Web Company Profile', 'CV Sejahtera', 8000000),
    ('PRJ03', 'E-Commerce Startup', 'PT Maju Mundur', 100000000),
	('PRJ04', 'AI Fraud Detection', 'Unicorn Fintech', 150000000),
	('PRJ05', 'IOT Agriculture App', 'Tani Maju Indonesia', 25000000);

INSERT INTO status (id_status, nama_status) VALUES
    ('ST01', 'Fulltime'),
    ('ST02', 'Freelance');

CREATE OR REPLACE FUNCTION dev_select()
RETURNS TABLE (
    _id_dev        VARCHAR,
    _nama          VARCHAR,
    _id_proyek     VARCHAR,
    _proyek        VARCHAR,
    _id_status     VARCHAR,
    _status        VARCHAR,
    _fitur_selesai INT,
    _jumlah_bug    INT,
    _skor          NUMERIC,
    _gaji          NUMERIC
)
LANGUAGE plpgsql AS $$
BEGIN
    RETURN QUERY
    SELECT
        d.id_dev,
        d.nama,
        d.id_proyek,
        p.nama_proyek,
        d.id_status,
        s.nama_status,
        d.fitur_selesai,
        d.jumlah_bug,
        d.skor,
        d.gaji
    FROM developer d
    LEFT JOIN proyek p ON d.id_proyek = p.id_proyek
    LEFT JOIN status s ON d.id_status = s.id_status
    ORDER BY d.id_dev;
END;
$$;

CREATE OR REPLACE FUNCTION dev_insert(
    _nama          VARCHAR,
    _id_proyek     VARCHAR,
    _id_status     VARCHAR,
    _fitur_selesai INT,
    _jumlah_bug    INT,
    _skor          NUMERIC,
    _gaji          NUMERIC
)
RETURNS INT
LANGUAGE plpgsql AS $$
BEGIN
    INSERT INTO developer (nama, id_proyek, id_status, fitur_selesai, jumlah_bug, skor, gaji)
    VALUES (_nama, _id_proyek, _id_status, _fitur_selesai, _jumlah_bug, _skor, _gaji);

    IF FOUND THEN
        RETURN 1;
    ELSE
        RETURN 0;
    END IF;
EXCEPTION WHEN OTHERS THEN
    RETURN 0;
END;
$$;

CREATE OR REPLACE FUNCTION dev_update(
    _id_dev        VARCHAR,
    _nama          VARCHAR,
    _id_proyek     VARCHAR,
    _id_status     VARCHAR,
    _fitur_selesai INT,
    _jumlah_bug    INT,
    _skor          NUMERIC,
    _gaji          NUMERIC
)
RETURNS INT
LANGUAGE plpgsql AS $$
BEGIN
    UPDATE developer
    SET
        nama          = _nama,
        id_proyek     = _id_proyek,
        id_status     = _id_status,
        fitur_selesai = _fitur_selesai,
        jumlah_bug    = _jumlah_bug,
        skor          = _skor,
        gaji          = _gaji
    WHERE id_dev = _id_dev;

    IF FOUND THEN
        RETURN 1;
    ELSE
        RETURN 0;
    END IF;
EXCEPTION WHEN OTHERS THEN
    RETURN 0;
END;
$$;

CREATE OR REPLACE FUNCTION dev_delete(_id_dev VARCHAR)
RETURNS INT
LANGUAGE plpgsql AS $$
BEGIN
    DELETE FROM developer WHERE id_dev = _id_dev;

    IF FOUND THEN
        RETURN 1;
    ELSE
        RETURN 0;
    END IF;
EXCEPTION WHEN OTHERS THEN
    RETURN 0;
END;
$$;

SELECT dev_insert('Afiq Mirza', 'PRJ01', 'ST01', 8, 2, 70, 6400000);
SELECT dev_insert('Muhammad Choiruzan',  'PRJ02', 'ST02', 6, 1, 88.89, 3000000);
