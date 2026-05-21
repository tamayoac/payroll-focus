-- Section 1: Query Writing

-- 1. Top 3 employees by total net salary paid in 2024
SELECT e.name, e.department, SUM(p.net_salary) AS total_net_salary
FROM Employees e
INNER JOIN Payroll p ON e.employee_id = p.employee_id
WHERE p.pay_date >= '2024-01-01' AND p.pay_date < '2025-01-01'
GROUP BY e.employee_id, e.name, e.department
ORDER BY total_net_salary DESC
LIMIT 3;


-- 2. Department-level summary
SELECT
    e.department,
    SUM(p.gross_salary) AS total_gross_salary,
    SUM(p.tax_amount) AS total_tax_deducted,
    AVG(p.net_salary) AS average_net_salary
FROM Employees e
INNER JOIN Payroll p ON e.employee_id = p.employee_id
GROUP BY e.department;


-- Section 2: Joins & Subqueries

-- 3. Employees who did not receive any payroll in 2024
-- Using LEFT JOIN approach: join on the 2024 records, keep only those with no match
SELECT e.employee_id, e.name, e.department, e.hire_date
FROM Employees e
LEFT JOIN Payroll p
    ON e.employee_id = p.employee_id
    AND p.pay_date >= '2024-01-01'
    AND p.pay_date < '2025-01-01'
WHERE p.payroll_id IS NULL;

-- Could also use NOT EXISTS if you prefer correlated subquery style:
-- SELECT e.* FROM Employees e
-- WHERE NOT EXISTS (
--     SELECT 1 FROM Payroll p
--     WHERE p.employee_id = e.employee_id
--       AND p.pay_date >= '2024-01-01' AND p.pay_date < '2025-01-01'
-- );


-- 4. Each employee's most recent pay date and net salary
SELECT e.name, e.department, p.pay_date AS most_recent_pay_date, p.net_salary
FROM Employees e
INNER JOIN Payroll p ON e.employee_id = p.employee_id
WHERE p.pay_date = (
    SELECT MAX(p2.pay_date)
    FROM Payroll p2
    WHERE p2.employee_id = e.employee_id
);


-- Section 3: Performance & Optimization

-- 5. Which columns to index in Payroll for pay_date filtering + employee_id aggregation?
--
-- I'd create two composite indexes:
--
CREATE INDEX ix_payroll_empid_paydate ON Payroll(employee_id, pay_date);
CREATE INDEX ix_payroll_paydate_empid ON Payroll(pay_date, employee_id)
    INCLUDE (gross_salary, tax_amount, net_salary);
--
-- Reasoning:
-- The first one covers queries grouped/filtered by employee then ordered by date
-- (e.g. "most recent pay date per employee"). B-tree left-prefix matching works
-- well here since employee_id leads.
--
-- The second one supports date-range filters (WHERE pay_date BETWEEN ...) followed
-- by employee grouping. Adding INCLUDE makes it a covering index so the engine
-- doesn't need to go back to the table for the salary columns.


-- 6. Why is this query inefficient?
--    SELECT * FROM Payroll WHERE YEAR(pay_date) = 2024;
--
-- The YEAR() function wraps the column, making the predicate non-sargable.
-- The engine can't do an index seek on pay_date because it has to compute
-- YEAR() for every single row first (full table scan).
--
-- Fix: use a range predicate so the index on pay_date can be used directly.

SELECT * FROM Payroll
WHERE pay_date >= '2024-01-01' AND pay_date < '2025-01-01';

-- This lets the optimizer perform an index range scan instead of a full scan.
-- Also consider replacing SELECT * with only needed columns to reduce I/O.


-- Section 4: Bonus

-- 7. Rank employees by total net salary within department (window function)
SELECT
    e.name,
    e.department,
    SUM(p.net_salary) AS total_net_salary,
    RANK() OVER (PARTITION BY e.department ORDER BY SUM(p.net_salary) DESC) AS rank_in_dept
FROM Employees e
INNER JOIN Payroll p ON e.employee_id = p.employee_id
GROUP BY e.employee_id, e.name, e.department
ORDER BY e.department, rank_in_dept;
