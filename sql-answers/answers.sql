-- 1
SELECT e.name, e.department, SUM(p.net_salary) total_net_salary
FROM Employees e
JOIN Payroll p ON e.employee_id = p.employee_id
WHERE p.pay_date >= '2024-01-01' AND p.pay_date < '2025-01-01'
GROUP BY e.employee_id, e.name, e.department
ORDER BY total_net_salary DESC
LIMIT 3;

-- 2
SELECT e.department,
       SUM(p.gross_salary) total_gross_salary,
       SUM(p.tax_amount) total_tax_deducted,
       AVG(p.net_salary) average_net_salary
FROM Employees e
JOIN Payroll p ON e.employee_id = p.employee_id
GROUP BY e.department;

-- 3
SELECT e.employee_id, e.name, e.department, e.hire_date
FROM Employees e
LEFT JOIN Payroll p ON e.employee_id = p.employee_id
  AND p.pay_date >= '2024-01-01' AND p.pay_date < '2025-01-01'
WHERE p.payroll_id IS NULL;

-- 4
SELECT e.name, e.department, p.pay_date most_recent_pay_date, p.net_salary
FROM Employees e
JOIN Payroll p ON e.employee_id = p.employee_id
WHERE p.pay_date = (
  SELECT MAX(p2.pay_date) FROM Payroll p2
  WHERE p2.employee_id = e.employee_id
);

-- 5
CREATE INDEX ix_payroll_emp_date ON Payroll(employee_id, pay_date);
CREATE INDEX ix_payroll_date_emp ON Payroll(pay_date, employee_id)
  INCLUDE (gross_salary, tax_amount, net_salary);

-- (employee_id, pay_date) helps queries that group by employee then filter/sort by date.
-- (pay_date, employee_id) with INCLUDE helps date-range filters with aggregation —
-- it becomes a covering index so the db doesn't have to hit the actual table rows.

-- 6
-- Original: SELECT * FROM Payroll WHERE YEAR(pay_date) = 2024;
-- YEAR() wraps the column so the db can't use any index on pay_date.
-- It ends up scanning every row to evaluate the function. Use a range instead:
SELECT * FROM Payroll
WHERE pay_date >= '2024-01-01' AND pay_date < '2025-01-01';

-- 7
SELECT e.name, e.department,
       SUM(p.net_salary) total_net_salary,
       RANK() OVER (PARTITION BY e.department ORDER BY SUM(p.net_salary) DESC) rank_in_dept
FROM Employees e
JOIN Payroll p ON e.employee_id = p.employee_id
GROUP BY e.employee_id, e.name, e.department
ORDER BY e.department, rank_in_dept;
