-- ============================================================
-- SQL Developer Technical Test (Payroll Focus) - Answers
-- ============================================================

-- ======================
-- SECTION 1: Query Writing (40%)
-- ======================

-- Question 1: Top 3 employees by total net salary paid in 2024
SELECT
    e.name,
    e.department,
    SUM(p.net_salary) AS total_net_salary
FROM Employees e
JOIN Payroll p ON e.employee_id = p.employee_id
WHERE p.pay_date >= '2024-01-01' AND p.pay_date < '2025-01-01'
GROUP BY e.employee_id, e.name, e.department
ORDER BY total_net_salary DESC
LIMIT 3;

-- Question 2: Department totals (gross salary, tax deducted, average net salary)
SELECT
    e.department,
    SUM(p.gross_salary) AS total_gross_salary,
    SUM(p.tax_amount) AS total_tax_deducted,
    AVG(p.net_salary) AS average_net_salary
FROM Employees e
JOIN Payroll p ON e.employee_id = p.employee_id
GROUP BY e.department
ORDER BY e.department;

-- ======================
-- SECTION 2: Joins & Subqueries (30%)
-- ======================

-- Question 3: Employees who have not received any payroll in 2024
SELECT e.employee_id, e.name, e.department, e.hire_date
FROM Employees e
LEFT JOIN Payroll p ON e.employee_id = p.employee_id
    AND p.pay_date >= '2024-01-01' AND p.pay_date < '2025-01-01'
WHERE p.payroll_id IS NULL;

-- Alternative using NOT EXISTS:
SELECT e.employee_id, e.name, e.department, e.hire_date
FROM Employees e
WHERE NOT EXISTS (
    SELECT 1 FROM Payroll p
    WHERE p.employee_id = e.employee_id
    AND p.pay_date >= '2024-01-01' AND p.pay_date < '2025-01-01'
);

-- Question 4: Each employee's most recent pay date and net salary
SELECT
    e.name,
    e.department,
    p.pay_date AS most_recent_pay_date,
    p.net_salary
FROM Employees e
JOIN Payroll p ON e.employee_id = p.employee_id
WHERE p.pay_date = (
    SELECT MAX(p2.pay_date)
    FROM Payroll p2
    WHERE p2.employee_id = e.employee_id
);

-- Alternative using ROW_NUMBER() window function:
SELECT name, department, pay_date AS most_recent_pay_date, net_salary
FROM (
    SELECT
        e.name,
        e.department,
        p.pay_date,
        p.net_salary,
        ROW_NUMBER() OVER (PARTITION BY e.employee_id ORDER BY p.pay_date DESC) AS rn
    FROM Employees e
    JOIN Payroll p ON e.employee_id = p.employee_id
) ranked
WHERE rn = 1;

-- ======================
-- SECTION 3: Performance & Optimization (20%)
-- ======================

-- Question 5: Indexing recommendations
--
-- Recommended indexes on the Payroll table:
--
-- 1. Composite index on (employee_id, pay_date):
CREATE INDEX idx_payroll_employee_paydate ON Payroll (employee_id, pay_date);
--
-- 2. Composite index on (pay_date, employee_id) with covering columns:
CREATE INDEX idx_payroll_paydate_employee ON Payroll (pay_date, employee_id)
    INCLUDE (gross_salary, tax_amount, net_salary);
--
-- WHY:
-- - The first index (employee_id, pay_date) optimizes queries that filter or
--   group by employee_id and then order/filter by pay_date. This directly
--   benefits Question 4 (most recent pay date per employee) and aggregation
--   queries grouped by employee_id.
--
-- - The second index (pay_date, employee_id) with INCLUDE columns optimizes
--   queries that filter by pay_date range (e.g., WHERE pay_date >= '2024-01-01')
--   and then group by employee_id. The INCLUDE clause makes it a covering index,
--   meaning the query can be answered entirely from the index without accessing
--   the base table (avoiding expensive table lookups).
--
-- - Together, these indexes cover the most common access patterns:
--   date-range filtering and employee-based aggregation.


-- Question 6: Query optimization
--
-- ORIGINAL (Inefficient):
--   SELECT * FROM Payroll WHERE YEAR(pay_date) = 2024;
--
-- WHY IT'S INEFFICIENT:
-- - Applying the YEAR() function on pay_date prevents the database from using
--   any index on the pay_date column. This is called a "non-sargable" predicate.
-- - The engine must evaluate YEAR(pay_date) for EVERY row in the table,
--   resulting in a full table scan regardless of available indexes.
-- - SELECT * retrieves all columns, even those not needed, increasing I/O.
--
-- OPTIMIZED VERSION:
SELECT *
FROM Payroll
WHERE pay_date >= '2024-01-01' AND pay_date < '2025-01-01';
--
-- WHY THIS IS BETTER:
-- - The range condition is sargable: the optimizer can use an index on pay_date
--   to seek directly to the relevant rows (index range scan instead of full scan).
-- - No function is applied to the column, preserving index usability.
-- - For further optimization, replace SELECT * with only the needed columns.


-- ======================
-- SECTION 4: Bonus (10%)
-- ======================

-- Question 7: Rank employees by total net salary within their department
SELECT
    e.name,
    e.department,
    SUM(p.net_salary) AS total_net_salary,
    RANK() OVER (
        PARTITION BY e.department
        ORDER BY SUM(p.net_salary) DESC
    ) AS department_rank
FROM Employees e
JOIN Payroll p ON e.employee_id = p.employee_id
GROUP BY e.employee_id, e.name, e.department
ORDER BY e.department, department_rank;
