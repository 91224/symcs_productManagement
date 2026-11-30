using System;
using System.Data;
using System.Windows.Forms;
using Oracle.ManagedDataAccess.Client;

namespace symcs_productManagement
{
    public partial class LoginForm : Form
    {
        private DbManager db = new DbManager();

        public LoginForm()
        {
            InitializeComponent();
            LoadDepartmentData();
        }

        // 부서 목록 불러오기
        private void LoadDepartmentData()
        {
            string sql = @"
                SELECT dept_id, dept_name
                FROM SYSTEM.DEPARTMENT
                ORDER BY dept_id";

            DataTable dt = db.GetData(sql);

            departmentComboBox.DataSource = dt;
            departmentComboBox.DisplayMember = "dept_name";
            departmentComboBox.ValueMember = "dept_id";
            departmentComboBox.SelectedIndex = -1;
        }

        // 로그인
        private void loginButton_Click(object sender, EventArgs e)
        {
            string empId = employeeIDTextBox.Text.Trim();
            string password = passwordTextBox.Text;

            if (empId == "" || password == "" ||
                departmentComboBox.SelectedIndex == -1)
            {
                MessageBox.Show("모든 항목을 입력해 주세요.");
                return;
            }

            int deptId = Convert.ToInt32(
                departmentComboBox.SelectedValue
            );

            string sql = @"
                SELECT e.emp_id, e.dept_id, d.dept_name
                FROM SYSTEM.EMPLOYEE e
                JOIN SYSTEM.DEPARTMENT d
                    ON e.dept_id = d.dept_id
                WHERE e.emp_id = :empId
                  AND e.emp_password = :password
                  AND e.dept_id = :deptId";

            DataTable dt = db.GetData(
                sql,
                new OracleParameter("empId", empId),
                new OracleParameter("password", password),
                new OracleParameter("deptId", deptId)
            );

            // 로그인 실패
            if (dt.Rows.Count == 0)
            {
                MessageBox.Show("사번, 비밀번호 또는 부서가 일치하지 않습니다.");
                return;
            }

            // 로그인 성공: 직원 정보 객체 생성
            Employee employee = new Employee
            {
                EmpId = dt.Rows[0]["emp_id"].ToString(),
                DeptId = Convert.ToInt32(dt.Rows[0]["dept_id"]),
                DeptName = dt.Rows[0]["dept_name"].ToString()
            };

            // 부서에 따라 화면 이동
            if(employee.DeptId == 1)
{
                AdminForm adminForm = new AdminForm(this, employee);
                adminForm.Show();
            }
            else
            {
                UserForm user = new UserForm(this, employee);
                user.Show();
            }

            this.Hide();
        }

        private void departmentComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
        }

        private void employeeIDTextBox_TextChanged(object sender, EventArgs e)
        {
        }

        private void passwordTextBox_TextChanged(object sender, EventArgs e)
        {
        }
    }
}
