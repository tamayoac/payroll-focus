-- 1.
SELECT e.name, e.department, SUM(p.net_salary) AS total_net_salary
FROM Employees e
INNER JOIN Payroll p ON e.employee_id = p.employee_id
WHERE p.pay_date >= '2024-01-01' AND p.pay_date < '2025-01-01'
GROUP BY e.employee_id, e.name, e.department
ORDER BY total_net_salary DESC
LIMIT 3;


-- 2.
SELECT
    e.department,
    SUM(p.gross_salary) AS total_gross_salary,
    SUM(p.tax_amount) AS total_tax_deducted,
    AVG(p.net_salary) AS average_net_salary
FROM Employees e
INNER JOIN Payroll p ON e.employee_id = p.employee_id
GROUP BY e.department;


-- 3.
SELECT e.employee_id, e.name, e.department, e.hire_date
FROM Employees e
LEFT JOIN Payroll p
    ON e.employee_id = p.employee_id
    AND p.pay_date >= '2024-01-01'
    AND p.pay_date < '2025-01-01'
WHERE p.payroll_id IS NULL;


-- 4.
SELECT e.name, e.department, p.pay_date AS most_recent_pay_date, p.net_salary
FROM Employees e
INNER JOIN Payroll p ON e.employee_id = p.employee_id
WHERE p.pay_date = (
    SELECT MAX(p2.pay_date)
    FROM Payroll p2
    WHERE p2.employee_id = e.employee_id
);


-- 5.
CREATE INDEX ix_payroll_emp_date ON Payroll(employee_id, pay_date);
CREATE INDEX ix_payroll_date_emp ON Payroll(pay_date, employee_id)
    INCLUDE (gross_salary, tax_amount, net_salary);

/*
First index supports grouping/filtering by employee_id then ordering by pay_date 
(benefits "most recent pay date per employee" queries via B-tree prefix matching).

Second index supports date-range WHERE clauses followed by employee_id grouping.
INCLUDE columns make it a covering index so the query avoids table lookups entirely.
*/


-- 6.
/*
Original: SELECT * FROM Payroll WHERE YEAR(pay_date) = 2024;

Problem: wrapping pay_date in YEAR() makes the predicate non-sargable — 
the engine evaluates the function on every row (full table scan) 
instead of seeking into an index on pay_date.

Optimized:
*/
SELECT * FROM Payroll
WHERE pay_date >= '2024-01-01' AND pay_date < '2025-01-01';


-- 7.
SELECT
    e.name,
    e.department,
    SUM(p.net_salary) AS total_net_salary,
    RANK() OVER (PARTITION BY e.department ORDER BY SUM(p.net_salary) DESC) AS rank_in_dept
FROM Employees e
INNER JOIN Payroll p ON e.employee_id = p.employee_id
GROUP BY e.employee_id, e.name, e.department
ORDER BY e.department, rank_in_dept;
