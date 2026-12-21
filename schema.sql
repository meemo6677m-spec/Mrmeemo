-- GSMCode.Pro server schema (MySQL 8.x)
-- Used by CheckSN.php and AIO_UsbLiter8/api.php (table: serial_numbers).
-- On Altare you do not have to run this manually if the app variable
-- GSMCODEPRO_DB_AUTO_INIT=1 is set: the server creates the table on first request.

CREATE TABLE IF NOT EXISTS serial_numbers (
    id BIGINT UNSIGNED NOT NULL AUTO_INCREMENT,
    serial VARCHAR(64) NOT NULL,
    service_id INT NOT NULL DEFAULT 1,
    is_authorized TINYINT(1) NOT NULL DEFAULT 0,
    created_at TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    PRIMARY KEY (id),
    KEY idx_serial_service (service_id, serial),
    KEY idx_service_authorized (service_id, is_authorized)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Example: authorize a serial for service 1 (CheckSN.php)
-- INSERT INTO serial_numbers (serial, service_id, is_authorized)
-- VALUES ('F2LXXXXXXXX', 1, 1);
