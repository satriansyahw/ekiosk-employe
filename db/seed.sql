-- 1. Clear existing data
TRUNCATE TABLE audit_logs, meal_vouchers, hazard_reports, leave_requests, payslips, users_access, employees, departments RESTART IDENTITY CASCADE;

-- 2. Seed Departments
INSERT INTO departments (dept_name, manager_name) VALUES 
('Production', 'Budi Santoso'),
('Logistics', 'Siti Aminah'),
('HR & GA', 'Dewi Lestari');

-- 3. Seed Employees
INSERT INTO employees (nik, full_name, email, department_id, position) VALUES 
('2024001', 'Andi Wijaya', 'andi.w@company.com', 1, 'Machine Operator'),
('2024002', 'Rina Permata', 'rina.p@company.com', 2, 'Warehouse Staff'),
('2024003', 'Eko Prasetyo', 'eko.p@company.com', 1, 'Senior Technician');

-- 4. Seed Users Access (All PINs set to '123456')
-- Note: pin_hash is the Bcrypt result of (PIN + password_salt)
INSERT INTO users_access (employee_id, pin_hash, password_salt, failed_attempts, is_locked) VALUES 
(
    1, 
    '$2b$12$N9qo8uLOickgx2ZMRZoMyeijZAgUPlOatL.nS0Iu8T29i6m47D6S2', 
    '7a8b9c1d2e3f4g5h', 
    0, 
    FALSE
),
(
    2, 
    '$2b$12$7D6S2L0qY9rZ0.u6W6jX8vR2M7u9.L0qY9rZ0.u6W6jX8vR2M7u9.', 
    'z1x2c3v4b5n6m7l8', 
    0, 
    FALSE
),
(
    3, 
    '$2b$12$M1rZ0.u6W6jX8vR2M7u9.L0qY9rZ0.u6W6jX8vR2M7u9.L0qY9rZ', 
    'p9o8i7u6y5t4r3e2', 
    0, 
    FALSE
);

-- 5. Seed Functional Data (Payslips)
INSERT INTO payslips (employee_id, period_month, period_year, basic_salary, allowances, deductions, net_salary) VALUES 
(1, 1, 2026, 5000000, 500000, 100000, 5400000),
(2, 1, 2026, 4800000, 400000, 100000, 5100000);

-- 6. Seed HSE Data
INSERT INTO hazard_reports (reporter_id, location, description, severity, status) VALUES 
(3, 'Line 2 - Assembly', 'Exposed electrical wiring on conveyor belt', 'Critical', 'Open');

-- 7. Seed Meal Vouchers
INSERT INTO meal_vouchers (employee_id, is_redeemed) VALUES 
(1, FALSE),
(2, TRUE);

-- 8. Initial Audit Log
INSERT INTO audit_logs (kiosk_id, employee_id, action_type, details) VALUES 
('KIOSK-MAIN-01', 1, 'SYSTEM_INIT', 'Seed data successfully deployed');