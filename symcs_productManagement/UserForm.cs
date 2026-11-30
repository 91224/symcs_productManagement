using System.Globalization;
using System;
using System.Data;
using System.Windows.Forms;
using Oracle.ManagedDataAccess.Client;

namespace symcs_productManagement
{
    public partial class UserForm : Form
    {
        private DbManager db = new DbManager();
        private Employee loginEmployee;
        private LoginForm loginForm;

        public UserForm(LoginForm login, Employee employee)
        {
            InitializeComponent();

            loginForm = login;
            loginEmployee = employee;

            // 로그인 부서 표시
            label3.Text = loginEmployee.DeptName + " | 환영합니다.";

            // 데이터 불러오기
            LoadProductData();
            LoadRequestData();

            // 데이터그리드뷰 설정
            dataGridView1.ReadOnly = true;
            dataGridView4.ReadOnly = true;

            dataGridView1.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dataGridView4.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            // 검색 기본값
            radioButton1.Checked = true;
            radioButton8.Checked = true;
        }

        // ==========================================
        // 물품 조회
        // ==========================================

        // 전체 물품 조회
        private void LoadProductData()
        {
            string sql = @"
        SELECT
            p.product_id AS 물품코드,
            p.product_name AS 물품명,
            p.product_quantity AS 물품수량,
            c.category_name AS 물품분류,
            s.location_name AS 보관위치
        FROM SYSTEM.PRODUCT p
        JOIN SYSTEM.PRODUCT_CATEGORY c
            ON p.category_id = c.category_id
        JOIN SYSTEM.STORAGE_LOCATION s
            ON p.location_id = s.location_id
        ORDER BY p.product_id";

            dataGridView1.DataSource = db.GetData(sql);
        }

        // 물품 검색
        private void productSearchButton_Click(object sender, EventArgs e)
        {
            string keyword = productSearchBox.Text.Trim();

            if (keyword == "")
            {
                LoadProductData();
                return;
            }

            string sql = @"
                SELECT
                    product_id AS 물품코드,
                    product_name AS 물품명,
                    product_quantity AS 물품수량,
                    category_id AS 분류코드,
                    location_id AS 보관위치코드
                FROM SYSTEM.PRODUCT
                WHERE ";

            DataTable dt;

            if (radioButton1.Checked)
            {
                if (!int.TryParse(keyword, out int productId))
                {
                    MessageBox.Show("물품코드는 숫자로 입력해 주세요.");
                    return;
                }

                sql += "product_id = :keyword";

                dt = db.GetData(
                    sql + " ORDER BY product_id",
                    new OracleParameter("keyword", productId)
                );
            }
            else if (radioButton2.Checked)
            {
                sql += "product_name LIKE :keyword";

                dt = db.GetData(
                    sql + " ORDER BY product_id",
                    new OracleParameter("keyword", "%" + keyword + "%")
                );
            }
            else
            {
                MessageBox.Show("검색 조건을 선택해 주세요.");
                return;
            }

            dataGridView1.DataSource = dt;
        }

        // 기존 디자이너에 CellClick 이벤트가 연결되어 있는 경우를 위한 메서드
        private void dataGridView1_CellClick(
            object sender, DataGridViewCellEventArgs e)
        {
            // 물품 조회 화면에서는 별도 입력란을 사용하지 않음
        }

        // ==========================================
        // 물품 신청 및 내역 조회
        // ==========================================

        // 로그인한 부서의 신청 내역만 조회
        private void LoadRequestData()
        {
            string sql = @"
                SELECT
                    r.request_id AS 신청번호,
                    r.product_id AS 물품코드,
                    p.product_name AS 신청물품,
                    r.request_quantity AS 신청수량,
                    TO_CHAR(r.request_date, 'YYYY-MM-DD') AS 신청일자,
                    r.request_status AS 처리상태,
                    d.dept_name AS 신청부서
                FROM SYSTEM.REQUEST r
                JOIN SYSTEM.PRODUCT p
                    ON r.product_id = p.product_id
                JOIN SYSTEM.DEPARTMENT d
                    ON r.dept_id = d.dept_id
                WHERE r.dept_id = :deptId
                ORDER BY r.request_id";

            dataGridView4.DataSource = db.GetData(
                sql,
                new OracleParameter("deptId", loginEmployee.DeptId)
            );
        }

        // 신청 검색
        private void requestSearchButton_Click(object sender, EventArgs e)
        {
            string keyword = requestSearchBox.Text.Trim();

            if (keyword == "")
            {
                LoadRequestData();
                return;
            }

            string sql = @"
                SELECT
                    r.request_id AS 신청번호,
                    r.product_id AS 물품코드,
                    p.product_name AS 신청물품,
                    r.request_quantity AS 신청수량,
                    TO_CHAR(r.request_date, 'YYYY-MM-DD') AS 신청일자,
                    r.request_status AS 처리상태,
                    d.dept_name AS 신청부서
                FROM SYSTEM.REQUEST r
                JOIN SYSTEM.PRODUCT p
                    ON r.product_id = p.product_id
                JOIN SYSTEM.DEPARTMENT d
                    ON r.dept_id = d.dept_id
                WHERE r.dept_id = :deptId
                  AND ";

            DataTable dt;

            if (radioButton8.Checked)
            {
                if (!int.TryParse(keyword, out int requestId))
                {
                    MessageBox.Show("신청번호는 숫자로 입력해 주세요.");
                    return;
                }

                sql += "r.request_id = :keyword";

                dt = db.GetData(
                    sql + " ORDER BY r.request_id",
                    new OracleParameter("deptId", loginEmployee.DeptId),
                    new OracleParameter("keyword", requestId)
                );
            }
            else if (radioButton7.Checked)
            {
                sql += "p.product_name LIKE :keyword";

                dt = db.GetData(
                    sql + " ORDER BY r.request_id",
                    new OracleParameter("deptId", loginEmployee.DeptId),
                    new OracleParameter("keyword", "%" + keyword + "%")
                );
            }
            else if (radioButton17.Checked)
            {
                if (!DateTime.TryParse(keyword, out DateTime searchDate))
                {
                    MessageBox.Show(
                        "신청일자를 날짜 형식으로 입력해 주세요. (예: 2026-11-26)"
                    );
                    return;
                }

                sql += "TRUNC(r.request_date) = :keyword";

                dt = db.GetData(
                    sql + " ORDER BY r.request_id",
                    new OracleParameter("deptId", loginEmployee.DeptId),
                    new OracleParameter("keyword", searchDate.Date)
                );
            }
            else
            {
                MessageBox.Show("검색 조건을 선택해 주세요.");
                return;
            }

            dataGridView4.DataSource = dt;
        }

        // 신청일자 입력값 검사
        private bool TryGetRequestDate(out DateTime requestDate)
        {
            requestDate = DateTime.MinValue;

            if (!int.TryParse(requestYear.Text, out int year) ||
                !int.TryParse(requestMonth.Text, out int month) ||
                !int.TryParse(requestDay.Text, out int day))
            {
                MessageBox.Show("신청일자를 올바르게 입력해 주세요.");
                return false;
            }

            try
            {
                requestDate = new DateTime(year, month, day);
                return true;
            }
            catch
            {
                MessageBox.Show("존재하지 않는 날짜입니다.");
                return false;
            }
        }

        // 신청 추가
        private void requestAddButton_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(productIDTextBox2.Text, out int productId) ||
                !int.TryParse(requestAmountTextBox.Text, out int quantity) ||
                quantity <= 0)
            {
                MessageBox.Show("물품코드와 신청수량을 올바르게 입력해 주세요.");
                return;
            }

            if (!TryGetRequestDate(out DateTime requestDate))
                return;

            try
            {
                // 마지막 신청번호 조회
                string selectSql = @"
                    SELECT NVL(MAX(request_id), 0)
                    FROM SYSTEM.REQUEST";

                DataTable dt = db.GetData(selectSql);

                // 마지막 신청번호 + 1
                int requestId = Convert.ToInt32(dt.Rows[0][0]) + 1;

                // 신청 등록
                string insertSql = @"
                    INSERT INTO SYSTEM.REQUEST
                    (request_id, request_quantity, request_date,
                     product_id, dept_id)
                    VALUES
                    (:requestId, :quantity, :requestDate,
                     :productId, :deptId)";

                db.ExecuteNonQuery(
                    insertSql,
                    new OracleParameter("requestId", requestId),
                    new OracleParameter("quantity", quantity),
                    new OracleParameter("requestDate", OracleDbType.Date)
                    {
                        Value = requestDate
                    },
                    new OracleParameter("productId", productId),
                    new OracleParameter("deptId", loginEmployee.DeptId)
                );

                MessageBox.Show(
                    "물품 신청이 완료되었습니다.\n신청번호: " + requestId
                );

                LoadRequestData();
                ClearRequestInput();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "신청 중 오류가 발생했습니다.\n" + ex.Message
                );
            }
        }

        // 디자이너에서 신청 추가 이벤트가 이 이름으로 연결된 경우 사용
        private void requestAddButton_Click_1(object sender, EventArgs e)
        {
            requestAddButton_Click(sender, e);
        }

        // 선택한 신청번호 가져오기
        private bool TryGetSelectedRequestId(out int requestId)
        {
            requestId = 0;

            if (dataGridView4.CurrentRow == null ||
                dataGridView4.CurrentRow.IsNewRow)
            {
                MessageBox.Show("신청 내역을 먼저 선택해 주세요.");
                return false;
            }

            object value =
                dataGridView4.CurrentRow.Cells["신청번호"].Value;

            if (value == null ||
                !int.TryParse(value.ToString(), out requestId))
            {
                MessageBox.Show("선택한 신청번호를 확인할 수 없습니다.");
                return false;
            }

            return true;
        }

        // 신청 수정
        private void requestModifyButton_Click(object sender, EventArgs e)
        {
            if (!TryGetSelectedRequestId(out int requestId))
                return;

            if (!int.TryParse(productIDTextBox2.Text, out int productId) ||
                !int.TryParse(requestAmountTextBox.Text, out int quantity) ||
                quantity <= 0)
            {
                MessageBox.Show("물품코드와 신청수량을 올바르게 입력해 주세요.");
                return;
            }

            if (!TryGetRequestDate(out DateTime requestDate))
                return;

            string sql = @"
                UPDATE SYSTEM.REQUEST
                SET product_id = :productId,
                    request_quantity = :quantity,
                    request_date = :requestDate
                WHERE request_id = :requestId
                  AND dept_id = :deptId";

            try
            {
                int result = db.ExecuteNonQuery(
                    sql,
                    new OracleParameter("productId", productId),
                    new OracleParameter("quantity", quantity),
                    new OracleParameter("requestDate", OracleDbType.Date)
                    {
                        Value = requestDate
                    },
                    new OracleParameter("requestId", requestId),
                    new OracleParameter("deptId", loginEmployee.DeptId)
                );

                if (result > 0)
                    MessageBox.Show("신청 내역을 수정했습니다.");
                else
                    MessageBox.Show("해당 신청 내역을 찾을 수 없습니다.");

                LoadRequestData();
                ClearRequestInput();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "수정 중 오류가 발생했습니다.\n" + ex.Message
                );
            }
        }

        // 신청 삭제
        private void requestDeleteButton_Click(object sender, EventArgs e)
        {
            if (!TryGetSelectedRequestId(out int requestId))
                return;

            DialogResult result = MessageBox.Show(
                "해당 신청 내역을 삭제하시겠습니까?",
                "신청 삭제",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result != DialogResult.Yes)
                return;

            string sql = @"
                DELETE FROM SYSTEM.REQUEST
                WHERE request_id = :requestId
                  AND dept_id = :deptId";

            try
            {
                int count = db.ExecuteNonQuery(
                    sql,
                    new OracleParameter("requestId", requestId),
                    new OracleParameter("deptId", loginEmployee.DeptId)
                );

                if (count > 0)
                    MessageBox.Show("신청 내역을 삭제했습니다.");
                else
                    MessageBox.Show("해당 신청 내역을 찾을 수 없습니다.");

                LoadRequestData();
                ClearRequestInput();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "삭제 중 오류가 발생했습니다.\n" + ex.Message
                );
            }
        }

        // 신청 목록 선택 시 입력란에 표시
        private void dataGridView4_CellClick(
            object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow row = dataGridView4.Rows[e.RowIndex];

            productIDTextBox2.Text =
                row.Cells["물품코드"].Value.ToString();

            requestAmountTextBox.Text =
                row.Cells["신청수량"].Value.ToString();

            DateTime date = DateTime.Parse(
                row.Cells["신청일자"].Value.ToString()
            );

            requestYear.Text = date.Year.ToString();
            requestMonth.Text = date.Month.ToString();
            requestDay.Text = date.Day.ToString();
        }

        // 신청 입력란 초기화
        private void ClearRequestInput()
        {
            productIDTextBox2.Clear();
            requestAmountTextBox.Clear();

            requestYear.Clear();
            requestMonth.Clear();
            requestDay.Clear();
        }

        // ==========================================
        // 로그아웃
        // ==========================================

        private void button1_Click_1(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "로그아웃하시겠습니까?",
                "로그아웃",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.Yes)
            {
                loginForm.Show();
                this.Close();
            }
        }
    }
}
