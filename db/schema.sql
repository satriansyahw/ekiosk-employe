CREATE TABLE departments (
    id SERIAL PRIMARY KEY,
    dept_name VARCHAR(100) NOT NULL,
    manager_name VARCHAR(100)
);

CREATE TABLE employees (
    id SERIAL PRIMARY KEY,
    nik VARCHAR(20) UNIQUE NOT NULL,
    full_name VARCHAR(150) NOT NULL,
    email VARCHAR(100),
    phone_number VARCHAR(20),
    department_id INT REFERENCES departments(id),
    position VARCHAR(100),
    join_date DATE DEFAULT CURRENT_DATE,
    is_active BOOLEAN DEFAULT TRUE
);

CREATE TABLE users_access (
    id SERIAL PRIMARY KEY,
    employee_id INT REFERENCES employees(id) ON DELETE CASCADE,
    pin_hash VARCHAR(255) NOT NULL,
    password_salt VARCHAR(255) NOT NULL,
    failed_attempts INT DEFAULT 0,
    is_locked BOOLEAN DEFAULT FALSE,
    lock_until TIMESTAMP,
    last_login_at TIMESTAMP,
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);

CREATE TABLE payslips (
    id SERIAL PRIMARY KEY,
    employee_id INT REFERENCES employees(id),
    period_month INT CHECK (period_month BETWEEN 1 AND 12),
    period_year INT,
    basic_salary DECIMAL(15, 2),
    allowances DECIMAL(15, 2) DEFAULT 0,
    deductions DECIMAL(15, 2) DEFAULT 0,
    net_salary DECIMAL(15, 2),
    file_path TEXT,
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);

CREATE TABLE leave_requests (
    id SERIAL PRIMARY KEY,
    employee_id INT REFERENCES employees(id),
    leave_type VARCHAR(50),
    start_date DATE NOT NULL,
    end_date DATE NOT NULL,
    reason TEXT,
    status VARCHAR(20) DEFAULT 'Pending',
    approved_by INT REFERENCES employees(id),
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);

CREATE TABLE hazard_reports (
    id SERIAL PRIMARY KEY,
    reporter_id INT REFERENCES employees(id),
    location VARCHAR(255) NOT NULL,
    description TEXT NOT NULL,
    photo_url TEXT,
    severity VARCHAR(20),
    status VARCHAR(20) DEFAULT 'Open',
    reported_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);

CREATE TABLE meal_vouchers (
    id SERIAL PRIMARY KEY,
    employee_id INT REFERENCES employees(id),
    issue_date DATE DEFAULT CURRENT_DATE,
    is_redeemed BOOLEAN DEFAULT FALSE,
    redeemed_at TIMESTAMP
);

CREATE TABLE audit_logs (
    id SERIAL PRIMARY KEY,
    kiosk_id VARCHAR(50),
    employee_id INT REFERENCES employees(id),
    action_type VARCHAR(50),
    ip_address VARCHAR(45),
    details TEXT,
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);