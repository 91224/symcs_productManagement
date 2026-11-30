using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Oracle.ManagedDataAccess.Client;

namespace symcs_productManagement
{
    public partial class AdminForm : Form
    {
        private LoginForm loginForm;
        private Employee loginEmployee;

        public AdminForm(LoginForm login, Employee employee)
        {
            InitializeComponent();

            loginForm = login;
            loginEmployee = employee;

            // 데이터 로드
            LoadProductData();
            LoadCategoryData();
            LoadStorageLocationData();
            LoadRequestData();
            LoadPurchaseOrderData();
            LoadReceiptData();
            LoadDisposalData();
            LoadDepartmentData();
            LoadSupplierData();

            // 콤보박스 데이터 로드
            LoadProductComboBoxData();
            LoadAdminComboBoxData();

            // 버튼 상태
            UpdateProductButtonState();
            UpdateProductCategoryButtonState();
            UpdateStorageLocationButtonState();
            UpdateRequestButtonState();
            UpdatePurchaseOrderButtonState();
            UpdateReceiptButtonState();
            UpdateDisposalButtonState();
            UpdateDepartmentButtonState();
            UpdateSupplierButtonState();
        }

        // ==========================================
        // 공통 기능
        // ==========================================

        // 공통 데이터 조회
        private void LoadGrid(DataGridView grid, string sql)
        {
            try
            {
                DbManager db = new DbManager();
                grid.DataSource = db.GetData(sql);
            }
            catch (Exception ex)
            {
                MessageBox.Show("데이터 조회 실패: " + ex.Message);
            }
        }

        // 공통 검색
        private void SearchGrid(
            DataGridView grid,
            string sql,
            params OracleParameter[] parameters)
        {
            try
            {
                DbManager db = new DbManager();
                grid.DataSource = db.GetData(sql, parameters);
            }
            catch (Exception ex)
            {
                MessageBox.Show("검색 실패: " + ex.Message);
            }
        }

        // 공통 데이터 변경
        private void ExecuteAdminCommand(
            string sql,
            OracleParameter[] parameters,
            string successMessage,
            Action reload,
            Action clear)
        {
            try
            {
                DbManager db = new DbManager();
                int result = db.ExecuteNonQuery(sql, parameters);

                if (result > 0)
                {
                    MessageBox.Show(successMessage);
                    reload?.Invoke();
                    clear?.Invoke();
                }
                else
                {
                    MessageBox.Show("변경된 데이터가 없습니다.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("작업 실패: " + ex.Message);
            }
        }

        // 물품 목록 조회
        private void LoadProductData()
        {
            string sql = @"
        SELECT
            p.product_id AS 물품번호,
            p.product_name AS 물품명,
            p.product_quantity AS 수량,
            c.category_name AS 분류,
            s.location_name AS 보관위치,
            p.category_id AS category_id,
            p.location_id AS location_id
        FROM product p
        JOIN product_category c
            ON p.category_id = c.category_id
        JOIN storage_location s
            ON p.location_id = s.location_id
        ORDER BY p.product_id";

            LoadGrid(productDataGridView, sql);
            SetProductGridColumnVisibility();
        }

        // 물품 목록의 내부용 FK 컬럼 숨기기
        private void SetProductGridColumnVisibility()
        {
            if (productDataGridView.Columns.Contains("category_id"))
                productDataGridView.Columns["category_id"].Visible = false;

            if (productDataGridView.Columns.Contains("location_id"))
                productDataGridView.Columns["location_id"].Visible = false;
        }

        // 물품 입력란 초기화
        private void ClearProductInput()
        {
            productIDTextBox.Clear();
            productNameTextBox.Clear();
            productAmountTextBox.Clear();

            productCategorycomboBox.SelectedIndex = -1;
            productLocationComboBox.SelectedIndex = -1;

            UpdateProductButtonState();
        }

        // 물품 그리드 선택 시 입력란에 데이터 표시
        private void productDataGridView_CellContentClick(
            object sender,
            DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow row = productDataGridView.Rows[e.RowIndex];

            productIDTextBox.Text = row.Cells["물품번호"].Value.ToString();
            productNameTextBox.Text = row.Cells["물품명"].Value.ToString();
            productAmountTextBox.Text = row.Cells["수량"].Value.ToString();

            productCategorycomboBox.SelectedValue =
                Convert.ToInt32(row.Cells["category_id"].Value);

            productLocationComboBox.SelectedValue =
                Convert.ToInt32(row.Cells["location_id"].Value);

            UpdateProductButtonState();
        }

        // 물품 분류 및 보관 위치 콤보박스 데이터 로드
        private void LoadProductComboBoxData()
        {
            DbManager db = new DbManager();

            try
            {
                string categorySql = @"
            SELECT category_id, category_name
            FROM product_category
            ORDER BY category_id";

                productCategorycomboBox.DataSource = db.GetData(categorySql);
                productCategorycomboBox.DisplayMember = "category_name";
                productCategorycomboBox.ValueMember = "category_id";
                productCategorycomboBox.SelectedIndex = -1;

                string locationSql = @"
            SELECT location_id, location_name
            FROM storage_location
            ORDER BY location_id";

                productLocationComboBox.DataSource = db.GetData(locationSql);
                productLocationComboBox.DisplayMember = "location_name";
                productLocationComboBox.ValueMember = "location_id";
                productLocationComboBox.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show("콤보박스 데이터 조회 실패: " + ex.Message);
            }
        }

        // 물품 입력값 변경 시 버튼 상태 갱신
        private void ProductInput_Changed(object sender, EventArgs e)
        {
            UpdateProductButtonState();
        }

        // 물품 입력값 검사
        private bool IsProductInputValid()
        {
            return int.TryParse(productIDTextBox.Text, out int productId)
                && productId > 0
                && !string.IsNullOrWhiteSpace(productNameTextBox.Text)
                && int.TryParse(productAmountTextBox.Text, out int quantity)
                && quantity >= 0
                && productCategorycomboBox.SelectedValue != null
                && productLocationComboBox.SelectedValue != null;
        }

        // 버튼 활성화 상태 변경
        private void UpdateProductButtonState()
        {
            bool isValid = IsProductInputValid();

            productAddButton.Enabled = isValid;
            productModifyButton.Enabled = isValid;
            productDeleteButton.Enabled = isValid;
        }

        private void LoadCategoryData()
        {
            LoadGrid(
                productCategoryDataGridView,
                "SELECT * FROM product_category ORDER BY category_id"
            );
        }

        // ==========================================
        // 물품분류관리
        // ==========================================

        // 물품분류 입력란 초기화
        private void ClearProductCategoryInput()
        {
            productCategoryIDTextBox.Clear();
            productCategoryNameTextBox.Clear();

            UpdateProductCategoryButtonState();
        }

        // 입력값 검사
        private bool IsProductCategoryInputValid()
        {
            return int.TryParse(productCategoryIDTextBox.Text, out int categoryId)
                && categoryId > 0
                && !string.IsNullOrWhiteSpace(productCategoryNameTextBox.Text);
        }

        // 입력값 변경 시 버튼 상태 갱신
        private void ProductCategoryInput_Changed(object sender, EventArgs e)
        {
            UpdateProductCategoryButtonState();
        }

        // 버튼 활성화 상태 변경
        private void UpdateProductCategoryButtonState()
        {
            bool isValid = IsProductCategoryInputValid();

            productCategoryAddButton.Enabled = isValid;
            productCategoryModifyButton.Enabled = isValid;
            productCategoryDeleteButton.Enabled = isValid;
        }

        // 그리드에서 물품분류 선택 시 입력란에 표시
        private void productCategoryDataGridView_CellContentClick(
            object sender,
            DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow row = productCategoryDataGridView.Rows[e.RowIndex];

            productCategoryIDTextBox.Text =
                row.Cells["category_id"].Value.ToString();

            productCategoryNameTextBox.Text =
                row.Cells["category_name"].Value.ToString();

            UpdateProductCategoryButtonState();
        }

        // 물품분류 검색

        private void productCategorySearchButton_Click(object sender, EventArgs e)
        {
            string keyword = productCategorySearchBox.Text.Trim();

            if (string.IsNullOrWhiteSpace(keyword))
            {
                MessageBox.Show("검색어를 입력해 주세요.");
                return;
            }

            string sql;
            OracleParameter parameter;

            if (findProductCategoryIDRadioButton.Checked)
            {
                if (!int.TryParse(keyword, out int categoryId))
                {
                    MessageBox.Show("분류 ID는 숫자로 입력해 주세요.");
                    return;
                }

                sql = @"
            SELECT *
            FROM product_category
            WHERE category_id = :keyword
            ORDER BY category_id";

                parameter = new OracleParameter("keyword", OracleDbType.Int32)
                {
                    Value = categoryId
                };
            }
            else if (findProductCategoryNameRadioButton.Checked)
            {
                sql = @"
            SELECT *
            FROM product_category
            WHERE category_name LIKE :keyword
            ORDER BY category_id";

                parameter = new OracleParameter("keyword", OracleDbType.Varchar2)
                {
                    Value = "%" + keyword + "%"
                };
            }
            else
            {
                MessageBox.Show("검색 조건을 선택해 주세요.");
                return;
            }

            SearchGrid(
                productCategoryDataGridView,
                sql,
                parameter
            );
        }

        // 물품분류 추가

        private void productCategoryAddButton_Click(object sender, EventArgs e)
        {
            if (!IsProductCategoryInputValid())
            {
                MessageBox.Show("모든 항목을 올바르게 입력해 주세요.");
                return;
            }

            string sql = @"
        INSERT INTO product_category
        (category_id, category_name)
        VALUES
        (:categoryId, :categoryName)";

            OracleParameter[] parameters =
            {
        new OracleParameter("categoryId", OracleDbType.Int32)
        {
            Value = int.Parse(productCategoryIDTextBox.Text)
        },
        new OracleParameter("categoryName", OracleDbType.Varchar2)
        {
            Value = productCategoryNameTextBox.Text.Trim()
        }
    };

            ExecuteAdminCommand(
                sql,
                parameters,
                "물품분류가 추가되었습니다.",
                LoadCategoryData,
                ClearProductCategoryInput
            );
        }

        // 물품분류 수정

        private void productCategoryModifyButton_Click(object sender, EventArgs e)
        {
            if (!IsProductCategoryInputValid())
            {
                MessageBox.Show("모든 항목을 올바르게 입력해 주세요.");
                return;
            }

            string sql = @"
        UPDATE product_category
        SET category_name = :categoryName
        WHERE category_id = :categoryId";

            OracleParameter[] parameters =
            {
        new OracleParameter("categoryName", OracleDbType.Varchar2)
        {
            Value = productCategoryNameTextBox.Text.Trim()
        },
        new OracleParameter("categoryId", OracleDbType.Int32)
        {
            Value = int.Parse(productCategoryIDTextBox.Text)
        }
    };

            ExecuteAdminCommand(
                sql,
                parameters,
                "물품분류가 수정되었습니다.",
                LoadCategoryData,
                ClearProductCategoryInput
            );
        }

        // 물품분류 삭제

        private void productCategoryDeleteButton_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(productCategoryIDTextBox.Text, out int categoryId)
                || categoryId <= 0)
            {
                MessageBox.Show("삭제할 물품분류를 선택해 주세요.");
                return;
            }

            DialogResult confirm = MessageBox.Show(
                "정말 해당 물품분류를 삭제하시겠습니까?",
                "물품분류 삭제",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (confirm != DialogResult.Yes)
                return;

            string sql = @"
        DELETE FROM product_category
        WHERE category_id = :categoryId";

            OracleParameter[] parameters =
            {
        new OracleParameter("categoryId", OracleDbType.Int32)
        {
            Value = categoryId
        }
    };

            ExecuteAdminCommand(
                sql,
                parameters,
                "물품분류가 삭제되었습니다.",
                LoadCategoryData,
                ClearProductCategoryInput
            );
        }

        private void LoadStorageLocationData()
        {
            LoadGrid(
                storageLocationDataGridView,
                "SELECT * FROM storage_location ORDER BY location_id"
            );
        }


        private void LoadRequestData()
        {
            LoadGrid(
                requestDataGridView,
                "SELECT * FROM request ORDER BY request_id"
            );
        }


        private void LoadPurchaseOrderData()
        {
            LoadGrid(
                purchaseOrderDataGridView,
                "SELECT * FROM purchase_order ORDER BY order_id"
            );
        }

        private void LoadReceiptData()
        {
            LoadGrid(
                receiptDataGridView,
                "SELECT * FROM receipt ORDER BY receipt_id"
            );
        }
        private void LoadDisposalData()
        {
            LoadGrid(
                disposalProductDataGridView,
                "SELECT * FROM disposal_product ORDER BY dispose_id"
            );
        }

        private void LoadDepartmentData()
        {
            LoadGrid(
                departmentDataGridView,
                "SELECT * FROM department ORDER BY dept_id"
            );
        }

        private void LoadSupplierData()
        {
            LoadGrid(
                supplierCompDataGridView,
                "SELECT * FROM supplier_comp ORDER BY comp_id"
            );
        }


        private void productSearchButton_Click(object sender, EventArgs e)
        {
            string keyword = productSearchBox.Text.Trim();

            if (string.IsNullOrWhiteSpace(keyword))
            {
                MessageBox.Show("검색어를 입력해 주세요.");
                return;
            }

            string sql;
            OracleParameter parameter;

            if (findProductIDRadioButton.Checked)
            {
                if (!int.TryParse(keyword, out int productId))
                {
                    MessageBox.Show("물품 ID는 숫자로 입력해 주세요.");
                    return;
                }

                sql = @"
            SELECT
                p.product_id AS 물품번호,
                p.product_name AS 물품명,
                p.product_quantity AS 수량,
                c.category_name AS 분류,
                s.location_name AS 보관위치,
                p.category_id AS category_id,
                p.location_id AS location_id
            FROM product p
            JOIN product_category c
                ON p.category_id = c.category_id
            JOIN storage_location s
                ON p.location_id = s.location_id
            WHERE p.product_id = :keyword";

                parameter = new OracleParameter("keyword", OracleDbType.Int32)
                {
                    Value = productId
                };
            }
            else if (findProductNameRadioButton.Checked)
            {
                sql = @"
            SELECT
                p.product_id AS 물품번호,
                p.product_name AS 물품명,
                p.product_quantity AS 수량,
                c.category_name AS 분류,
                s.location_name AS 보관위치,
                p.category_id AS category_id,
                p.location_id AS location_id
            FROM product p
            JOIN product_category c
                ON p.category_id = c.category_id
            JOIN storage_location s
                ON p.location_id = s.location_id
            WHERE p.product_name LIKE :keyword
            ORDER BY p.product_id";

                parameter = new OracleParameter("keyword", OracleDbType.Varchar2)
                {
                    Value = "%" + keyword + "%"
                };
            }
            else
            {
                MessageBox.Show("검색 조건을 선택해 주세요.");
                return;
            }

            try
            {
                DbManager db = new DbManager();
                productDataGridView.DataSource = db.GetData(sql, parameter);
                SetProductGridColumnVisibility();
            }
            catch (Exception ex)
            {
                MessageBox.Show("검색 실패: " + ex.Message);
            }
        }

        private void productAddButton_Click(object sender, EventArgs e)
        {
            if (!IsProductInputValid())
            {
                MessageBox.Show("모든 항목을 올바르게 입력해 주세요.");
                return;
            }

            DbManager db = new DbManager();

            string sql = @"
        INSERT INTO product
        (product_id, product_name, product_quantity, category_id, location_id)
        VALUES
        (:productId, :productName, :quantity, :categoryId, :locationId)";

            try
            {
                int result = db.ExecuteNonQuery(sql,
                    new OracleParameter("productId", OracleDbType.Int32)
                    {
                        Value = int.Parse(productIDTextBox.Text)
                    },
                    new OracleParameter("productName", OracleDbType.Varchar2)
                    {
                        Value = productNameTextBox.Text.Trim()
                    },
                    new OracleParameter("quantity", OracleDbType.Int32)
                    {
                        Value = int.Parse(productAmountTextBox.Text)
                    },
                    new OracleParameter("categoryId", OracleDbType.Int32)
                    {
                        Value = Convert.ToInt32(productCategorycomboBox.SelectedValue)
                    },
                    new OracleParameter("locationId", OracleDbType.Int32)
                    {
                        Value = Convert.ToInt32(productLocationComboBox.SelectedValue)
                    }
                );

                if (result > 0)
                {
                    MessageBox.Show("물품이 추가되었습니다.");
                    LoadProductData();
                    ClearProductInput();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("물품 추가 실패: " + ex.Message);
            }
        }

        private void productModifyButton_Click(object sender, EventArgs e)
        {
            if (!IsProductInputValid())
            {
                MessageBox.Show("모든 항목을 올바르게 입력해 주세요.");
                return;
            }

            DbManager db = new DbManager();

            string sql = @"
        UPDATE product
        SET product_name = :productName,
            product_quantity = :quantity,
            category_id = :categoryId,
            location_id = :locationId
        WHERE product_id = :productId";

            try
            {
                int result = db.ExecuteNonQuery(sql,
                    new OracleParameter("productName", OracleDbType.Varchar2)
                    {
                        Value = productNameTextBox.Text.Trim()
                    },
                    new OracleParameter("quantity", OracleDbType.Int32)
                    {
                        Value = int.Parse(productAmountTextBox.Text)
                    },
                    new OracleParameter("categoryId", OracleDbType.Int32)
                    {
                        Value = Convert.ToInt32(productCategorycomboBox.SelectedValue)
                    },
                    new OracleParameter("locationId", OracleDbType.Int32)
                    {
                        Value = Convert.ToInt32(productLocationComboBox.SelectedValue)
                    },
                    new OracleParameter("productId", OracleDbType.Int32)
                    {
                        Value = int.Parse(productIDTextBox.Text)
                    }
                );

                if (result > 0)
                {
                    MessageBox.Show("물품 정보가 수정되었습니다.");
                    LoadProductData();
                    ClearProductInput();
                }
                else
                {
                    MessageBox.Show("해당 물품을 찾을 수 없습니다.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("물품 수정 실패: " + ex.Message);
            }
        }

        private void productDeleteButton_Click(object sender, EventArgs e)
        {
            if (!IsProductInputValid())
            {
                MessageBox.Show("삭제할 물품을 선택해 주세요.");
                return;
            }

            DialogResult confirm = MessageBox.Show(
                "정말 해당 물품을 삭제하시겠습니까?",
                "물품 삭제",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (confirm != DialogResult.Yes)
                return;

            DbManager db = new DbManager();

            string sql = @"
        DELETE FROM product
        WHERE product_id = :productId";

            try
            {
                int result = db.ExecuteNonQuery(sql,
                    new OracleParameter("productId", OracleDbType.Int32)
                    {
                        Value = int.Parse(productIDTextBox.Text)
                    }
                );

                if (result > 0)
                {
                    MessageBox.Show("물품이 삭제되었습니다.");
                    LoadProductData();
                    ClearProductInput();
                }
                else
                {
                    MessageBox.Show("해당 물품을 찾을 수 없습니다.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("물품 삭제 실패: " + ex.Message);
            }
        }

        // ==========================================
        // 공통 보조 메서드
        // ==========================================

        // 검색어 비어있는지 확인
        private bool CheckKeyword(string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
            {
                MessageBox.Show("검색어를 입력해 주세요.");
                return false;
            }
            return true;
        }

        // ID(숫자) 검색
        private void SearchById(
            DataGridView grid,
            string table,
            string idColumn,
            string keyword,
            string label)
        {
            if (!int.TryParse(keyword, out int id))
            {
                MessageBox.Show(label + "는 숫자로 입력해 주세요.");
                return;
            }

            string sql = "SELECT * FROM " + table +
                         " WHERE " + idColumn + " = :keyword" +
                         " ORDER BY " + idColumn;

            SearchGrid(
                grid,
                sql,
                new OracleParameter("keyword", OracleDbType.Int32) { Value = id }
            );
        }

        // 날짜 검색 (예: 2026-11-26)
        private void SearchByDate(
            DataGridView grid,
            string table,
            string idColumn,
            string dateColumn,
            string keyword)
        {
            if (!DateTime.TryParse(keyword, out DateTime date))
            {
                MessageBox.Show("날짜는 2026-11-26 형식으로 입력해 주세요.");
                return;
            }

            string sql = "SELECT * FROM " + table +
                         " WHERE TRUNC(" + dateColumn + ") = :keyword" +
                         " ORDER BY " + idColumn;

            SearchGrid(
                grid,
                sql,
                new OracleParameter("keyword", OracleDbType.Date) { Value = date.Date }
            );
        }

        // 문자열(LIKE) 검색: sql 안에 :keyword 가 있어야 함
        private void SearchByText(DataGridView grid, string sql, string keyword)
        {
            SearchGrid(
                grid,
                sql,
                new OracleParameter("keyword", OracleDbType.Varchar2)
                {
                    Value = "%" + keyword + "%"
                }
            );
        }

        // 년/월/일 텍스트박스 -> DateTime 변환 (잘못된 날짜면 false)
        private bool TryGetDate(
            TextBox yearBox,
            TextBox monthBox,
            TextBox dayBox,
            out DateTime date)
        {
            date = DateTime.MinValue;

            if (!int.TryParse(yearBox.Text, out int y)
                || !int.TryParse(monthBox.Text, out int m)
                || !int.TryParse(dayBox.Text, out int d))
                return false;

            if (y < 1900 || y > 2100 || m < 1 || m > 12)
                return false;

            if (d < 1 || d > DateTime.DaysInMonth(y, m))
                return false;

            date = new DateTime(y, m, d);
            return true;
        }

        // DB 날짜값 -> 년/월/일 텍스트박스에 표시
        private void SetDateBoxes(
            object value,
            TextBox yearBox,
            TextBox monthBox,
            TextBox dayBox)
        {
            if (value == null || value == DBNull.Value)
            {
                yearBox.Clear();
                monthBox.Clear();
                dayBox.Clear();
                return;
            }

            DateTime dt = Convert.ToDateTime(value);
            yearBox.Text = dt.Year.ToString();
            monthBox.Text = dt.Month.ToString();
            dayBox.Text = dt.Day.ToString();
        }

        // 상태 콤보박스 항목 채우기 (디자이너에서 이미 항목을 넣었으면 그대로 사용)
        private void FillStatusComboBox(ComboBox combo)
        {
            if (combo.DataSource == null && combo.Items.Count == 0)
            {
                combo.Items.AddRange(new object[]
                {
                    "접수 대기중", "처리중", "완료", "반려"
                });
            }
            combo.SelectedIndex = -1;
        }

        // 부서 콤보박스(보관위치, 신청) + 상태 콤보박스 데이터 로드
        private void LoadAdminComboBoxData()
        {
            try
            {
                DbManager db = new DbManager();
                string sql = "SELECT dept_id, dept_name FROM department ORDER BY dept_id";

                // 콤보박스끼리 선택이 같이 움직이지 않도록 각각 따로 조회
                depatementComboBox.DataSource = db.GetData(sql);
                depatementComboBox.DisplayMember = "dept_name";
                depatementComboBox.ValueMember = "dept_id";
                depatementComboBox.SelectedIndex = -1;

                requestDepartmentComboBox.DataSource = db.GetData(sql);
                requestDepartmentComboBox.DisplayMember = "dept_name";
                requestDepartmentComboBox.ValueMember = "dept_id";
                requestDepartmentComboBox.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show("콤보박스 데이터 조회 실패: " + ex.Message);
            }

            FillStatusComboBox(requestStatComboBox);
            FillStatusComboBox(purchaseOrderStatComboBox);
            FillStatusComboBox(disposalProductStatComboBox);
        }

        // ==========================================
        // 보관위치관리
        // ==========================================

        private void ReloadStorageLocation()
        {
            LoadStorageLocationData();
            LoadProductComboBoxData();
        }

        private void ClearStorageLocationInput()
        {
            storageLocationIDTextBox.Clear();
            storageLocationNameTextBox.Clear();
            depatementComboBox.SelectedIndex = -1;
            UpdateStorageLocationButtonState();
        }

        private bool IsStorageLocationIdValid()
        {
            return int.TryParse(storageLocationIDTextBox.Text, out int id) && id > 0;
        }

        private bool IsStorageLocationInputValid()
        {
            return IsStorageLocationIdValid()
                && !string.IsNullOrWhiteSpace(storageLocationNameTextBox.Text)
                && depatementComboBox.SelectedValue != null;
        }

        private void UpdateStorageLocationButtonState()
        {
            bool isValid = IsStorageLocationInputValid();

            storageLocationAddButton.Enabled = isValid;
            storageLocationModifyButton.Enabled = isValid;
            storageLocationDeleteButton.Enabled = IsStorageLocationIdValid();
        }

        private void storageLocationDataGridView_CellClick(
            object sender,
            DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow row = storageLocationDataGridView.Rows[e.RowIndex];

            storageLocationIDTextBox.Text = row.Cells["location_id"].Value.ToString();
            storageLocationNameTextBox.Text = row.Cells["location_name"].Value.ToString();
            depatementComboBox.SelectedValue = Convert.ToInt32(row.Cells["dept_id"].Value);

            UpdateStorageLocationButtonState();
        }

        private void storageLocationSearchBox_TextChanged(object sender, EventArgs e) { }

        private void storageLocationSearchButton_Click(object sender, EventArgs e)
        {
            string keyword = storageLocationSearchBox.Text.Trim();
            if (!CheckKeyword(keyword))
                return;

            if (findStorageLocationIDRadioButton.Checked)
            {
                SearchById(storageLocationDataGridView, "storage_location",
                    "location_id", keyword, "보관위치 ID");
            }
            else if (findStorageLocationNameRadioButton.Checked)
            {
                SearchByText(storageLocationDataGridView,
                    @"SELECT * FROM storage_location
                      WHERE location_name LIKE :keyword
                      ORDER BY location_id", keyword);
            }
            else
            {
                MessageBox.Show("검색 조건을 선택해 주세요.");
            }
        }

        private void storageLocationIDTextBox_TextChanged(object sender, EventArgs e)
        {
            UpdateStorageLocationButtonState();
        }

        private void storageLocationNameTextBox_TextChanged(object sender, EventArgs e)
        {
            UpdateStorageLocationButtonState();
        }

        private void depatementComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateStorageLocationButtonState();
        }

        private void storageLocationAddButton_Click(object sender, EventArgs e)
        {
            if (!IsStorageLocationInputValid())
            {
                MessageBox.Show("모든 항목을 올바르게 입력해 주세요.");
                return;
            }

            string sql = @"
        INSERT INTO storage_location
        (location_id, location_name, dept_id)
        VALUES
        (:locationId, :locationName, :deptId)";

            OracleParameter[] parameters =
            {
                new OracleParameter("locationId", OracleDbType.Int32)
                    { Value = int.Parse(storageLocationIDTextBox.Text) },
                new OracleParameter("locationName", OracleDbType.Varchar2)
                    { Value = storageLocationNameTextBox.Text.Trim() },
                new OracleParameter("deptId", OracleDbType.Int32)
                    { Value = Convert.ToInt32(depatementComboBox.SelectedValue) }
            };

            ExecuteAdminCommand(sql, parameters, "보관위치가 추가되었습니다.",
                ReloadStorageLocation, ClearStorageLocationInput);
        }

        private void storageLocationModifyButton_Click(object sender, EventArgs e)
        {
            if (!IsStorageLocationInputValid())
            {
                MessageBox.Show("모든 항목을 올바르게 입력해 주세요.");
                return;
            }

            string sql = @"
        UPDATE storage_location
        SET location_name = :locationName,
            dept_id = :deptId
        WHERE location_id = :locationId";

            OracleParameter[] parameters =
            {
                new OracleParameter("locationName", OracleDbType.Varchar2)
                    { Value = storageLocationNameTextBox.Text.Trim() },
                new OracleParameter("deptId", OracleDbType.Int32)
                    { Value = Convert.ToInt32(depatementComboBox.SelectedValue) },
                new OracleParameter("locationId", OracleDbType.Int32)
                    { Value = int.Parse(storageLocationIDTextBox.Text) }
            };

            ExecuteAdminCommand(sql, parameters, "보관위치가 수정되었습니다.",
                ReloadStorageLocation, ClearStorageLocationInput);
        }

        private void storageLocationDeleteButton_Click(object sender, EventArgs e)
        {
            if (!IsStorageLocationIdValid())
            {
                MessageBox.Show("삭제할 보관위치를 선택해 주세요.");
                return;
            }

            DialogResult confirm = MessageBox.Show(
                "정말 해당 보관위치를 삭제하시겠습니까?",
                "보관위치 삭제",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes)
                return;

            string sql = "DELETE FROM storage_location WHERE location_id = :locationId";

            OracleParameter[] parameters =
            {
                new OracleParameter("locationId", OracleDbType.Int32)
                    { Value = int.Parse(storageLocationIDTextBox.Text) }
            };

            ExecuteAdminCommand(sql, parameters, "보관위치가 삭제되었습니다.",
                ReloadStorageLocation, ClearStorageLocationInput);
        }

        // ==========================================
        // 신청관리
        // ==========================================

        private void ClearRequestInput()
        {
            requestIDTextBox.Clear();
            productIDTextBox2.Clear();
            requestAmountTextBox.Clear();
            requestYear.Clear();
            requestMonth.Clear();
            requestDay.Clear();
            requestStatComboBox.SelectedIndex = -1;
            requestDepartmentComboBox.SelectedIndex = -1;
            UpdateRequestButtonState();
        }

        private bool IsRequestIdValid()
        {
            return int.TryParse(requestIDTextBox.Text, out int id) && id > 0;
        }

        private bool IsRequestInputValid()
        {
            return IsRequestIdValid()
                && int.TryParse(productIDTextBox2.Text, out int productId) && productId > 0
                && int.TryParse(requestAmountTextBox.Text, out int quantity) && quantity > 0
                && TryGetDate(requestYear, requestMonth, requestDay, out _)
                && requestStatComboBox.SelectedIndex != -1
                && requestDepartmentComboBox.SelectedValue != null;
        }

        private void UpdateRequestButtonState()
        {
            bool isValid = IsRequestInputValid();

            requestAddButton.Enabled = isValid;
            requestModifyButton.Enabled = isValid;
            requestDeleteButton.Enabled = IsRequestIdValid();
        }

        private void requestDataGridView_CellClick(
            object sender,
            DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow row = requestDataGridView.Rows[e.RowIndex];

            requestIDTextBox.Text = row.Cells["request_id"].Value.ToString();
            productIDTextBox2.Text = row.Cells["product_id"].Value.ToString();
            requestAmountTextBox.Text = row.Cells["request_quantity"].Value.ToString();
            SetDateBoxes(row.Cells["request_date"].Value,
                requestYear, requestMonth, requestDay);
            requestStatComboBox.SelectedIndex = requestStatComboBox.FindStringExact(
                Convert.ToString(row.Cells["request_status"].Value));
            object deptValue = row.Cells["dept_id"].Value;

            if (deptValue != null && deptValue != DBNull.Value)
            {
                requestDepartmentComboBox.SelectedValue =
                    Convert.ToInt32(deptValue);
            }
            else
            {
                requestDepartmentComboBox.SelectedIndex = -1;
            }

            UpdateRequestButtonState();
        }

        private void requestSearchBox_TextChanged(object sender, EventArgs e) { }

        private void requestSearchButton_Click(object sender, EventArgs e)
        {
            string keyword = requestSearchBox.Text.Trim();
            if (!CheckKeyword(keyword))
                return;

            if (findRequestIDRadioButton.Checked)
            {
                SearchById(requestDataGridView, "request",
                    "request_id", keyword, "신청 ID");
            }
            else if (findRequestProductRadioButton.Checked)
            {
                // 물품명으로 검색
                SearchByText(requestDataGridView,
                    @"SELECT * FROM request
                      WHERE product_id IN (
                          SELECT product_id FROM product
                          WHERE product_name LIKE :keyword)
                      ORDER BY request_id", keyword);
            }
            else if (findRequestDateRadioButton.Checked)
            {
                SearchByDate(requestDataGridView, "request",
                    "request_id", "request_date", keyword);
            }
            else
            {
                MessageBox.Show("검색 조건을 선택해 주세요.");
            }
        }

        private void requestIDTextBox_TextChanged(object sender, EventArgs e) { UpdateRequestButtonState(); }
        private void productIDTextBox2_TextChanged(object sender, EventArgs e) { UpdateRequestButtonState(); }
        private void requestAmountTextBox_TextChanged(object sender, EventArgs e) { UpdateRequestButtonState(); }
        private void requestYear_TextChanged(object sender, EventArgs e) { UpdateRequestButtonState(); }
        private void requestMonth_TextChanged(object sender, EventArgs e) { UpdateRequestButtonState(); }
        private void requestDay_TextChanged(object sender, EventArgs e) { UpdateRequestButtonState(); }
        private void requestStatComboBox_SelectedIndexChanged(object sender, EventArgs e) { UpdateRequestButtonState(); }
        private void requestDepartmentComboBox_SelectedIndexChanged(object sender, EventArgs e) { UpdateRequestButtonState(); }

        private void requestAddButton_Click(object sender, EventArgs e)
        {
            if (!IsRequestInputValid())
            {
                MessageBox.Show("모든 항목을 올바르게 입력해 주세요.");
                return;
            }

            TryGetDate(requestYear, requestMonth, requestDay, out DateTime date);

            string sql = @"
        INSERT INTO request
        (request_id, request_quantity, request_date, request_status, product_id, dept_id)
        VALUES
        (:requestId, :quantity, :requestDate, :status, :productId, :deptId)";

            OracleParameter[] parameters =
            {
                new OracleParameter("requestId", OracleDbType.Int32)
                    { Value = int.Parse(requestIDTextBox.Text) },
                new OracleParameter("quantity", OracleDbType.Int32)
                    { Value = int.Parse(requestAmountTextBox.Text) },
                new OracleParameter("requestDate", OracleDbType.Date)
                    { Value = date },
                new OracleParameter("status", OracleDbType.Varchar2)
                    { Value = requestStatComboBox.Text },
                new OracleParameter("productId", OracleDbType.Int32)
                    { Value = int.Parse(productIDTextBox2.Text) },
                new OracleParameter("deptId", OracleDbType.Int32)
                    { Value = Convert.ToInt32(requestDepartmentComboBox.SelectedValue) }
            };

            ExecuteAdminCommand(sql, parameters, "신청이 추가되었습니다.",
                LoadRequestData, ClearRequestInput);
        }

        private void requestModifyButton_Click(object sender, EventArgs e)
        {
            if (!IsRequestInputValid())
            {
                MessageBox.Show("모든 항목을 올바르게 입력해 주세요.");
                return;
            }

            TryGetDate(requestYear, requestMonth, requestDay, out DateTime date);

            string sql = @"
        UPDATE request
        SET request_quantity = :quantity,
            request_date = :requestDate,
            request_status = :status,
            product_id = :productId,
            dept_id = :deptId
        WHERE request_id = :requestId";

            OracleParameter[] parameters =
            {
                new OracleParameter("quantity", OracleDbType.Int32)
                    { Value = int.Parse(requestAmountTextBox.Text) },
                new OracleParameter("requestDate", OracleDbType.Date)
                    { Value = date },
                new OracleParameter("status", OracleDbType.Varchar2)
                    { Value = requestStatComboBox.Text },
                new OracleParameter("productId", OracleDbType.Int32)
                    { Value = int.Parse(productIDTextBox2.Text) },
                new OracleParameter("deptId", OracleDbType.Int32)
                    { Value = Convert.ToInt32(requestDepartmentComboBox.SelectedValue) },
                new OracleParameter("requestId", OracleDbType.Int32)
                    { Value = int.Parse(requestIDTextBox.Text) }
            };

            ExecuteAdminCommand(sql, parameters, "신청이 수정되었습니다.",
                LoadRequestData, ClearRequestInput);
        }

        private void requestDeleteButton_Click(object sender, EventArgs e)
        {
            if (!IsRequestIdValid())
            {
                MessageBox.Show("삭제할 신청을 선택해 주세요.");
                return;
            }

            DialogResult confirm = MessageBox.Show(
                "정말 해당 신청을 삭제하시겠습니까?",
                "신청 삭제",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes)
                return;

            string sql = "DELETE FROM request WHERE request_id = :requestId";

            OracleParameter[] parameters =
            {
                new OracleParameter("requestId", OracleDbType.Int32)
                    { Value = int.Parse(requestIDTextBox.Text) }
            };

            ExecuteAdminCommand(sql, parameters, "신청이 삭제되었습니다.",
                LoadRequestData, ClearRequestInput);
        }

        // ==========================================
        // 발주관리
        // ==========================================

        private void ClearPurchaseOrderInput()
        {
            purchaseOrderIDTextBox.Clear();
            purchaseOrderAmountTextBox.Clear();
            purchaseOrderYearTextBox.Clear();
            purchaseOrderMonthTextBox.Clear();
            purchaseOrderDayTextBox.Clear();
            purchaseOrderStatComboBox.SelectedIndex = -1;
            purchaseOrderSupplierCompTextBox.Clear();
            UpdatePurchaseOrderButtonState();
        }

        private bool IsPurchaseOrderIdValid()
        {
            return int.TryParse(purchaseOrderIDTextBox.Text, out int id) && id > 0;
        }

        private bool IsPurchaseOrderInputValid()
        {
            return IsPurchaseOrderIdValid()
                && int.TryParse(purchaseOrderAmountTextBox.Text, out int quantity) && quantity > 0
                && TryGetDate(purchaseOrderYearTextBox, purchaseOrderMonthTextBox,
                       purchaseOrderDayTextBox, out _)
                && purchaseOrderStatComboBox.SelectedIndex != -1
                && int.TryParse(purchaseOrderSupplierCompTextBox.Text, out int compId) && compId > 0;
        }

        private void UpdatePurchaseOrderButtonState()
        {
            bool isValid = IsPurchaseOrderInputValid();

            purchaseOrderAddButton.Enabled = isValid;
            purchaseOrderModifyButton.Enabled = isValid;
            purchaseOrderDeleteButton.Enabled = IsPurchaseOrderIdValid();
        }

        private void purchaseOrderDataGridView_CellClick(
            object sender,
            DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow row = purchaseOrderDataGridView.Rows[e.RowIndex];

            purchaseOrderIDTextBox.Text = row.Cells["order_id"].Value.ToString();
            purchaseOrderAmountTextBox.Text = row.Cells["order_quantity"].Value.ToString();
            SetDateBoxes(row.Cells["order_date"].Value,
                purchaseOrderYearTextBox, purchaseOrderMonthTextBox, purchaseOrderDayTextBox);
            purchaseOrderStatComboBox.SelectedIndex = purchaseOrderStatComboBox.FindStringExact(
                Convert.ToString(row.Cells["order_status"].Value));
            purchaseOrderSupplierCompTextBox.Text = row.Cells["comp_id"].Value.ToString();

            UpdatePurchaseOrderButtonState();
        }

        private void purchaseOrderSearchBox_TextChanged(object sender, EventArgs e) { }

        private void purchaseOrderSearchButton_Click(object sender, EventArgs e)
        {
            string keyword = purchaseOrderSearchBox.Text.Trim();
            if (!CheckKeyword(keyword))
                return;

            if (findpurchaseOrderIDRadioButton.Checked)
            {
                SearchById(purchaseOrderDataGridView, "purchase_order",
                    "order_id", keyword, "발주 ID");
            }
            else if (findpurchaseOrderProductRadioButton.Checked)
            {
                // 발주 테이블에는 물품 컬럼이 없어서 거래처명으로 검색
                SearchByText(purchaseOrderDataGridView,
                    @"SELECT * FROM purchase_order
                      WHERE comp_id IN (
                          SELECT comp_id FROM supplier_comp
                          WHERE comp_name LIKE :keyword)
                      ORDER BY order_id", keyword);
            }
            else if (findpurchaseOrderDateRadioButton.Checked)
            {
                SearchByDate(purchaseOrderDataGridView, "purchase_order",
                    "order_id", "order_date", keyword);
            }
            else
            {
                MessageBox.Show("검색 조건을 선택해 주세요.");
            }
        }

        private void purchaseOrderIDTextBox_TextChanged(object sender, EventArgs e) { UpdatePurchaseOrderButtonState(); }
        private void purchaseOrderAmountTextBox_TextChanged(object sender, EventArgs e) { UpdatePurchaseOrderButtonState(); }
        private void purchaseOrderYearTextBox_TextChanged(object sender, EventArgs e) { UpdatePurchaseOrderButtonState(); }
        private void purchaseOrderMonthTextBox_TextChanged(object sender, EventArgs e) { UpdatePurchaseOrderButtonState(); }
        private void purchaseOrderDayTextBox_TextChanged(object sender, EventArgs e) { UpdatePurchaseOrderButtonState(); }
        private void purchaseOrderStatComboBox_SelectedIndexChanged(object sender, EventArgs e) { UpdatePurchaseOrderButtonState(); }
        private void purchaseOrderSupplierCompTextBox_TextChanged(object sender, EventArgs e) { UpdatePurchaseOrderButtonState(); }

        private void purchaseOrderAddButton_Click(object sender, EventArgs e)
        {
            if (!IsPurchaseOrderInputValid())
            {
                MessageBox.Show("모든 항목을 올바르게 입력해 주세요.");
                return;
            }

            TryGetDate(purchaseOrderYearTextBox, purchaseOrderMonthTextBox,
                purchaseOrderDayTextBox, out DateTime date);

            string sql = @"
        INSERT INTO purchase_order
        (order_id, order_quantity, order_date, order_status, comp_id)
        VALUES
        (:orderId, :quantity, :orderDate, :status, :compId)";

            OracleParameter[] parameters =
            {
                new OracleParameter("orderId", OracleDbType.Int32)
                    { Value = int.Parse(purchaseOrderIDTextBox.Text) },
                new OracleParameter("quantity", OracleDbType.Int32)
                    { Value = int.Parse(purchaseOrderAmountTextBox.Text) },
                new OracleParameter("orderDate", OracleDbType.Date)
                    { Value = date },
                new OracleParameter("status", OracleDbType.Varchar2)
                    { Value = purchaseOrderStatComboBox.Text },
                new OracleParameter("compId", OracleDbType.Int32)
                    { Value = int.Parse(purchaseOrderSupplierCompTextBox.Text) }
            };

            ExecuteAdminCommand(sql, parameters, "발주가 추가되었습니다.",
                LoadPurchaseOrderData, ClearPurchaseOrderInput);
        }

        private void purchaseOrderModifyButton_Click(object sender, EventArgs e)
        {
            if (!IsPurchaseOrderInputValid())
            {
                MessageBox.Show("모든 항목을 올바르게 입력해 주세요.");
                return;
            }

            TryGetDate(purchaseOrderYearTextBox, purchaseOrderMonthTextBox,
                purchaseOrderDayTextBox, out DateTime date);

            string sql = @"
        UPDATE purchase_order
        SET order_quantity = :quantity,
            order_date = :orderDate,
            order_status = :status,
            comp_id = :compId
        WHERE order_id = :orderId";

            OracleParameter[] parameters =
            {
                new OracleParameter("quantity", OracleDbType.Int32)
                    { Value = int.Parse(purchaseOrderAmountTextBox.Text) },
                new OracleParameter("orderDate", OracleDbType.Date)
                    { Value = date },
                new OracleParameter("status", OracleDbType.Varchar2)
                    { Value = purchaseOrderStatComboBox.Text },
                new OracleParameter("compId", OracleDbType.Int32)
                    { Value = int.Parse(purchaseOrderSupplierCompTextBox.Text) },
                new OracleParameter("orderId", OracleDbType.Int32)
                    { Value = int.Parse(purchaseOrderIDTextBox.Text) }
            };

            ExecuteAdminCommand(sql, parameters, "발주가 수정되었습니다.",
                LoadPurchaseOrderData, ClearPurchaseOrderInput);
        }

        private void purchaseOrderDeleteButton_Click(object sender, EventArgs e)
        {
            if (!IsPurchaseOrderIdValid())
            {
                MessageBox.Show("삭제할 발주를 선택해 주세요.");
                return;
            }

            DialogResult confirm = MessageBox.Show(
                "정말 해당 발주를 삭제하시겠습니까?",
                "발주 삭제",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes)
                return;

            string sql = "DELETE FROM purchase_order WHERE order_id = :orderId";

            OracleParameter[] parameters =
            {
                new OracleParameter("orderId", OracleDbType.Int32)
                    { Value = int.Parse(purchaseOrderIDTextBox.Text) }
            };

            ExecuteAdminCommand(sql, parameters, "발주가 삭제되었습니다.",
                LoadPurchaseOrderData, ClearPurchaseOrderInput);
        }

        // ==========================================
        // 입고관리
        // ==========================================

        private void ClearReceiptInput()
        {
            receiptIDTextBox.Clear();
            receiptAmountTextBox.Clear();
            receiptYearTextBox.Clear();
            receiptMonthTextBox.Clear();
            receiptDayTextBox.Clear();
            receiptProductTextBox.Clear();
            receiptSupplierCompTextBox.Clear();
            UpdateReceiptButtonState();
        }

        private bool IsReceiptIdValid()
        {
            return int.TryParse(receiptIDTextBox.Text, out int id) && id > 0;
        }

        private bool IsReceiptInputValid()
        {
            return IsReceiptIdValid()
                && int.TryParse(receiptAmountTextBox.Text, out int quantity) && quantity > 0
                && TryGetDate(receiptYearTextBox, receiptMonthTextBox,
                       receiptDayTextBox, out _)
                && int.TryParse(receiptProductTextBox.Text, out int productId) && productId > 0
                && int.TryParse(receiptSupplierCompTextBox.Text, out int compId) && compId > 0;
        }

        private void UpdateReceiptButtonState()
        {
            bool isValid = IsReceiptInputValid();

            receiptAddButton.Enabled = isValid;
            receiptModifyButton.Enabled = isValid;
            receiptDeleteButton.Enabled = IsReceiptIdValid();
        }

        private void receiptDataGridView_CellClick(
            object sender,
            DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow row = receiptDataGridView.Rows[e.RowIndex];

            receiptIDTextBox.Text = row.Cells["receipt_id"].Value.ToString();
            receiptAmountTextBox.Text = row.Cells["receipt_quantity"].Value.ToString();
            SetDateBoxes(row.Cells["receipt_date"].Value,
                receiptYearTextBox, receiptMonthTextBox, receiptDayTextBox);
            receiptProductTextBox.Text = row.Cells["product_id"].Value.ToString();
            receiptSupplierCompTextBox.Text = row.Cells["comp_id"].Value.ToString();

            UpdateReceiptButtonState();
        }

        private void receiptSearchBox_TextChanged(object sender, EventArgs e) { }

        private void receiptSearchButton_Click(object sender, EventArgs e)
        {
            string keyword = receiptSearchBox.Text.Trim();
            if (!CheckKeyword(keyword))
                return;

            if (findReceiptIDRadioButton.Checked)
            {
                SearchById(receiptDataGridView, "receipt",
                    "receipt_id", keyword, "입고 ID");
            }
            else if (findReceiptDateRadioButton.Checked)
            {
                SearchByDate(receiptDataGridView, "receipt",
                    "receipt_id", "receipt_date", keyword);
            }
            else
            {
                MessageBox.Show("검색 조건을 선택해 주세요.");
            }
        }

        private void receiptIDTextBox_TextChanged(object sender, EventArgs e) { UpdateReceiptButtonState(); }
        private void receiptAmountTextBox_TextChanged(object sender, EventArgs e) { UpdateReceiptButtonState(); }
        private void receiptYearTextBox_TextChanged(object sender, EventArgs e) { UpdateReceiptButtonState(); }
        private void receiptMonthTextBox_TextChanged(object sender, EventArgs e) { UpdateReceiptButtonState(); }
        private void receiptDayTextBox_TextChanged(object sender, EventArgs e) { UpdateReceiptButtonState(); }
        private void receiptProductTextBox_TextChanged(object sender, EventArgs e) { UpdateReceiptButtonState(); }
        private void receiptSupplierCompTextBox_TextChanged(object sender, EventArgs e) { UpdateReceiptButtonState(); }

        private void receiptAddButton_Click(object sender, EventArgs e)
        {
            if (!IsReceiptInputValid())
            {
                MessageBox.Show("모든 항목을 올바르게 입력해 주세요.");
                return;
            }

            TryGetDate(receiptYearTextBox, receiptMonthTextBox,
                receiptDayTextBox, out DateTime date);

            string sql = @"
        INSERT INTO receipt
        (receipt_id, receipt_quantity, receipt_date, product_id, comp_id)
        VALUES
        (:receiptId, :quantity, :receiptDate, :productId, :compId)";

            OracleParameter[] parameters =
            {
                new OracleParameter("receiptId", OracleDbType.Int32)
                    { Value = int.Parse(receiptIDTextBox.Text) },
                new OracleParameter("quantity", OracleDbType.Int32)
                    { Value = int.Parse(receiptAmountTextBox.Text) },
                new OracleParameter("receiptDate", OracleDbType.Date)
                    { Value = date },
                new OracleParameter("productId", OracleDbType.Int32)
                    { Value = int.Parse(receiptProductTextBox.Text) },
                new OracleParameter("compId", OracleDbType.Int32)
                    { Value = int.Parse(receiptSupplierCompTextBox.Text) }
            };

            ExecuteAdminCommand(sql, parameters, "입고가 추가되었습니다.",
                LoadReceiptData, ClearReceiptInput);
        }

        private void receiptModifyButton_Click(object sender, EventArgs e)
        {
            if (!IsReceiptInputValid())
            {
                MessageBox.Show("모든 항목을 올바르게 입력해 주세요.");
                return;
            }

            TryGetDate(receiptYearTextBox, receiptMonthTextBox,
                receiptDayTextBox, out DateTime date);

            string sql = @"
        UPDATE receipt
        SET receipt_quantity = :quantity,
            receipt_date = :receiptDate,
            product_id = :productId,
            comp_id = :compId
        WHERE receipt_id = :receiptId";

            OracleParameter[] parameters =
            {
                new OracleParameter("quantity", OracleDbType.Int32)
                    { Value = int.Parse(receiptAmountTextBox.Text) },
                new OracleParameter("receiptDate", OracleDbType.Date)
                    { Value = date },
                new OracleParameter("productId", OracleDbType.Int32)
                    { Value = int.Parse(receiptProductTextBox.Text) },
                new OracleParameter("compId", OracleDbType.Int32)
                    { Value = int.Parse(receiptSupplierCompTextBox.Text) },
                new OracleParameter("receiptId", OracleDbType.Int32)
                    { Value = int.Parse(receiptIDTextBox.Text) }
            };

            ExecuteAdminCommand(sql, parameters, "입고가 수정되었습니다.",
                LoadReceiptData, ClearReceiptInput);
        }

        private void receiptDeleteButton_Click(object sender, EventArgs e)
        {
            if (!IsReceiptIdValid())
            {
                MessageBox.Show("삭제할 입고를 선택해 주세요.");
                return;
            }

            DialogResult confirm = MessageBox.Show(
                "정말 해당 입고를 삭제하시겠습니까?",
                "입고 삭제",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes)
                return;

            string sql = "DELETE FROM receipt WHERE receipt_id = :receiptId";

            OracleParameter[] parameters =
            {
                new OracleParameter("receiptId", OracleDbType.Int32)
                    { Value = int.Parse(receiptIDTextBox.Text) }
            };

            ExecuteAdminCommand(sql, parameters, "입고가 삭제되었습니다.",
                LoadReceiptData, ClearReceiptInput);
        }

        // ==========================================
        // 폐기관리
        // ==========================================

        private void ClearDisposalInput()
        {
            disposalProductIDTextBox.Clear();
            disposalProductProductIDTextBox.Clear();
            disposalProductAmountTextBox.Clear();
            disposalProductResTextBox.Clear();
            disposalProductYearTextBox.Clear();
            disposalProductMonthTextBox.Clear();
            disposalProductDayTextBox.Clear();
            disposalProductStatComboBox.SelectedIndex = -1;
            UpdateDisposalButtonState();
        }

        private bool IsDisposalIdValid()
        {
            return int.TryParse(disposalProductIDTextBox.Text, out int id) && id > 0;
        }

        private bool IsDisposalInputValid()
        {
            return IsDisposalIdValid()
                && int.TryParse(disposalProductProductIDTextBox.Text, out int productId) && productId > 0
                && int.TryParse(disposalProductAmountTextBox.Text, out int quantity) && quantity > 0
                && !string.IsNullOrWhiteSpace(disposalProductResTextBox.Text)
                && TryGetDate(disposalProductYearTextBox, disposalProductMonthTextBox,
                       disposalProductDayTextBox, out _)
                && disposalProductStatComboBox.SelectedIndex != -1;
        }

        private void UpdateDisposalButtonState()
        {
            bool isValid = IsDisposalInputValid();

            disposalProductAddButton.Enabled = isValid;
            disposalProductModifyButton.Enabled = isValid;
            disposalProductDeleteButton.Enabled = IsDisposalIdValid();
        }

        private void disposalProductDataGridView_CellClick(
            object sender,
            DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow row = disposalProductDataGridView.Rows[e.RowIndex];

            disposalProductIDTextBox.Text = row.Cells["dispose_id"].Value.ToString();
            disposalProductProductIDTextBox.Text = row.Cells["product_id"].Value.ToString();
            disposalProductAmountTextBox.Text = row.Cells["dispose_quantity"].Value.ToString();
            disposalProductResTextBox.Text = Convert.ToString(row.Cells["dispose_res"].Value);
            SetDateBoxes(row.Cells["dispose_date"].Value,
                disposalProductYearTextBox, disposalProductMonthTextBox, disposalProductDayTextBox);
            disposalProductStatComboBox.SelectedIndex = disposalProductStatComboBox.FindStringExact(
                Convert.ToString(row.Cells["dispose_status"].Value));

            UpdateDisposalButtonState();
        }

        private void disposalProductSearchBox_TextChanged(object sender, EventArgs e) { }

        private void disposalProductSearchButton_Click(object sender, EventArgs e)
        {
            string keyword = disposalProductSearchBox.Text.Trim();
            if (!CheckKeyword(keyword))
                return;

            if (findDisposalProductIDRadioButton.Checked)
            {
                SearchById(disposalProductDataGridView, "disposal_product",
                    "dispose_id", keyword, "폐기 ID");
            }
            else if (findDisposalProductDateRadioButton.Checked)
            {
                SearchByDate(disposalProductDataGridView, "disposal_product",
                    "dispose_id", "dispose_date", keyword);
            }
            else
            {
                MessageBox.Show("검색 조건을 선택해 주세요.");
            }
        }

        private void disposalProductIDTextBox_TextChanged(object sender, EventArgs e) { UpdateDisposalButtonState(); }
        private void disposalProductProductIDTextBox_TextChanged(object sender, EventArgs e) { UpdateDisposalButtonState(); }
        private void disposalProductAmountTextBox_TextChanged(object sender, EventArgs e) { UpdateDisposalButtonState(); }
        private void disposalProductResTextBox_TextChanged(object sender, EventArgs e) { UpdateDisposalButtonState(); }
        private void disposalProductYearTextBox_TextChanged(object sender, EventArgs e) { UpdateDisposalButtonState(); }
        private void disposalProductMonthTextBox_TextChanged(object sender, EventArgs e) { UpdateDisposalButtonState(); }
        private void disposalProductDayTextBox_TextChanged(object sender, EventArgs e) { UpdateDisposalButtonState(); }
        private void disposalProductStatComboBox_SelectedIndexChanged(object sender, EventArgs e) { UpdateDisposalButtonState(); }

        private void disposalProductAddButton_Click(object sender, EventArgs e)
        {
            if (!IsDisposalInputValid())
            {
                MessageBox.Show("모든 항목을 올바르게 입력해 주세요.");
                return;
            }

            TryGetDate(disposalProductYearTextBox, disposalProductMonthTextBox,
                disposalProductDayTextBox, out DateTime date);

            string sql = @"
        INSERT INTO disposal_product
        (dispose_id, dispose_quantity, dispose_res, dispose_date, dispose_status, product_id)
        VALUES
        (:disposeId, :quantity, :reason, :disposeDate, :status, :productId)";

            OracleParameter[] parameters =
            {
                new OracleParameter("disposeId", OracleDbType.Int32)
                    { Value = int.Parse(disposalProductIDTextBox.Text) },
                new OracleParameter("quantity", OracleDbType.Int32)
                    { Value = int.Parse(disposalProductAmountTextBox.Text) },
                new OracleParameter("reason", OracleDbType.Varchar2)
                    { Value = disposalProductResTextBox.Text.Trim() },
                new OracleParameter("disposeDate", OracleDbType.Date)
                    { Value = date },
                new OracleParameter("status", OracleDbType.Varchar2)
                    { Value = disposalProductStatComboBox.Text },
                new OracleParameter("productId", OracleDbType.Int32)
                    { Value = int.Parse(disposalProductProductIDTextBox.Text) }
            };

            ExecuteAdminCommand(sql, parameters, "폐기가 추가되었습니다.",
                LoadDisposalData, ClearDisposalInput);
        }

        private void disposalProductModifyButton_Click(object sender, EventArgs e)
        {
            if (!IsDisposalInputValid())
            {
                MessageBox.Show("모든 항목을 올바르게 입력해 주세요.");
                return;
            }

            TryGetDate(disposalProductYearTextBox, disposalProductMonthTextBox,
                disposalProductDayTextBox, out DateTime date);

            string sql = @"
        UPDATE disposal_product
        SET dispose_quantity = :quantity,
            dispose_res = :reason,
            dispose_date = :disposeDate,
            dispose_status = :status,
            product_id = :productId
        WHERE dispose_id = :disposeId";

            OracleParameter[] parameters =
            {
                new OracleParameter("quantity", OracleDbType.Int32)
                    { Value = int.Parse(disposalProductAmountTextBox.Text) },
                new OracleParameter("reason", OracleDbType.Varchar2)
                    { Value = disposalProductResTextBox.Text.Trim() },
                new OracleParameter("disposeDate", OracleDbType.Date)
                    { Value = date },
                new OracleParameter("status", OracleDbType.Varchar2)
                    { Value = disposalProductStatComboBox.Text },
                new OracleParameter("productId", OracleDbType.Int32)
                    { Value = int.Parse(disposalProductProductIDTextBox.Text) },
                new OracleParameter("disposeId", OracleDbType.Int32)
                    { Value = int.Parse(disposalProductIDTextBox.Text) }
            };

            ExecuteAdminCommand(sql, parameters, "폐기가 수정되었습니다.",
                LoadDisposalData, ClearDisposalInput);
        }

        private void disposalProductDeleteButton_Click(object sender, EventArgs e)
        {
            if (!IsDisposalIdValid())
            {
                MessageBox.Show("삭제할 폐기를 선택해 주세요.");
                return;
            }

            DialogResult confirm = MessageBox.Show(
                "정말 해당 폐기를 삭제하시겠습니까?",
                "폐기 삭제",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes)
                return;

            string sql = "DELETE FROM disposal_product WHERE dispose_id = :disposeId";

            OracleParameter[] parameters =
            {
                new OracleParameter("disposeId", OracleDbType.Int32)
                    { Value = int.Parse(disposalProductIDTextBox.Text) }
            };

            ExecuteAdminCommand(sql, parameters, "폐기가 삭제되었습니다.",
                LoadDisposalData, ClearDisposalInput);
        }

        // ==========================================
        // 부서관리
        // ==========================================

        // 부서가 바뀌면 부서 콤보박스도 다시 불러오기
        private void ReloadDepartment()
        {
            LoadDepartmentData();
            LoadAdminComboBoxData();
        }

        private void ClearDepartmentInput()
        {
            departmentIDTextBox.Clear();
            departmentNameTextBox.Clear();
            UpdateDepartmentButtonState();
        }

        private bool IsDepartmentIdValid()
        {
            return int.TryParse(departmentIDTextBox.Text, out int id) && id > 0;
        }

        private bool IsDepartmentInputValid()
        {
            return IsDepartmentIdValid()
                && !string.IsNullOrWhiteSpace(departmentNameTextBox.Text);
        }

        private void UpdateDepartmentButtonState()
        {
            bool isValid = IsDepartmentInputValid();

            departmentAddButton.Enabled = isValid;
            departmentModifyButton.Enabled = isValid;
            departmentDeleteButton.Enabled = IsDepartmentIdValid();
        }

        private void departmentDataGridView_CellClick(
            object sender,
            DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow row = departmentDataGridView.Rows[e.RowIndex];

            departmentIDTextBox.Text = row.Cells["dept_id"].Value.ToString();
            departmentNameTextBox.Text = row.Cells["dept_name"].Value.ToString();

            UpdateDepartmentButtonState();
        }

        private void departmentSearchBox_TextChanged(object sender, EventArgs e) { }

        private void departmentSearchButton_Click(object sender, EventArgs e)
        {
            string keyword = departmentSearchBox.Text.Trim();
            if (!CheckKeyword(keyword))
                return;

            if (findDepartmentIDRadioButton.Checked)
            {
                SearchById(departmentDataGridView, "department",
                    "dept_id", keyword, "부서 ID");
            }
            else if (findDepartmentNameRadioButton.Checked)
            {
                SearchByText(departmentDataGridView,
                    @"SELECT * FROM department
                      WHERE dept_name LIKE :keyword
                      ORDER BY dept_id", keyword);
            }
            else
            {
                MessageBox.Show("검색 조건을 선택해 주세요.");
            }
        }

        private void departmentIDTextBox_TextChanged(object sender, EventArgs e) { UpdateDepartmentButtonState(); }
        private void departmentNameTextBox_TextChanged(object sender, EventArgs e) { UpdateDepartmentButtonState(); }

        private void departmentAddButton_Click(object sender, EventArgs e)
        {
            if (!IsDepartmentInputValid())
            {
                MessageBox.Show("모든 항목을 올바르게 입력해 주세요.");
                return;
            }

            string sql = @"
        INSERT INTO department
        (dept_id, dept_name)
        VALUES
        (:deptId, :deptName)";

            OracleParameter[] parameters =
            {
                new OracleParameter("deptId", OracleDbType.Int32)
                    { Value = int.Parse(departmentIDTextBox.Text) },
                new OracleParameter("deptName", OracleDbType.Varchar2)
                    { Value = departmentNameTextBox.Text.Trim() }
            };

            ExecuteAdminCommand(sql, parameters, "부서가 추가되었습니다.",
                ReloadDepartment, ClearDepartmentInput);
        }

        private void departmentModifyButton_Click(object sender, EventArgs e)
        {
            if (!IsDepartmentInputValid())
            {
                MessageBox.Show("모든 항목을 올바르게 입력해 주세요.");
                return;
            }

            string sql = @"
        UPDATE department
        SET dept_name = :deptName
        WHERE dept_id = :deptId";

            OracleParameter[] parameters =
            {
                new OracleParameter("deptName", OracleDbType.Varchar2)
                    { Value = departmentNameTextBox.Text.Trim() },
                new OracleParameter("deptId", OracleDbType.Int32)
                    { Value = int.Parse(departmentIDTextBox.Text) }
            };

            ExecuteAdminCommand(sql, parameters, "부서가 수정되었습니다.",
                ReloadDepartment, ClearDepartmentInput);
        }

        private void departmentDeleteButton_Click(object sender, EventArgs e)
        {
            if (!IsDepartmentIdValid())
            {
                MessageBox.Show("삭제할 부서를 선택해 주세요.");
                return;
            }

            DialogResult confirm = MessageBox.Show(
                "정말 해당 부서를 삭제하시겠습니까?",
                "부서 삭제",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes)
                return;

            string sql = "DELETE FROM department WHERE dept_id = :deptId";

            OracleParameter[] parameters =
            {
                new OracleParameter("deptId", OracleDbType.Int32)
                    { Value = int.Parse(departmentIDTextBox.Text) }
            };

            ExecuteAdminCommand(sql, parameters, "부서가 삭제되었습니다.",
                ReloadDepartment, ClearDepartmentInput);
        }

        // ==========================================
        // 거래처관리
        // ==========================================

        private void ClearSupplierInput()
        {
            supplierCompIDTextBox.Clear();
            supplierCompNameTextBox.Clear();
            supplierCompPresTextBox.Clear();
            supplierCompNumberTextBox.Clear();
            supplierCompAdressTextBox.Clear();
            UpdateSupplierButtonState();
        }

        private bool IsSupplierIdValid()
        {
            return int.TryParse(supplierCompIDTextBox.Text, out int id) && id > 0;
        }

        private bool IsSupplierInputValid()
        {
            return IsSupplierIdValid()
                && !string.IsNullOrWhiteSpace(supplierCompNameTextBox.Text)
                && !string.IsNullOrWhiteSpace(supplierCompPresTextBox.Text)
                && !string.IsNullOrWhiteSpace(supplierCompNumberTextBox.Text)
                && !string.IsNullOrWhiteSpace(supplierCompAdressTextBox.Text);
        }

        private void UpdateSupplierButtonState()
        {
            bool isValid = IsSupplierInputValid();

            supplierCompAddButton.Enabled = isValid;
            supplierCompModifyButton.Enabled = isValid;
            supplierCompDeleteButton.Enabled = IsSupplierIdValid();
        }

        private void supplierCompDataGridView_CellClick(
            object sender,
            DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow row = supplierCompDataGridView.Rows[e.RowIndex];

            supplierCompIDTextBox.Text = row.Cells["comp_id"].Value.ToString();
            supplierCompNameTextBox.Text = Convert.ToString(row.Cells["comp_name"].Value);
            supplierCompPresTextBox.Text = Convert.ToString(row.Cells["comp_pres"].Value);
            supplierCompNumberTextBox.Text = Convert.ToString(row.Cells["comp_number"].Value);
            supplierCompAdressTextBox.Text = Convert.ToString(row.Cells["comp_adress"].Value);

            UpdateSupplierButtonState();
        }

        private void supplierCompSearchBox_TextChanged(object sender, EventArgs e) { }

        private void supplierCompSearchButton_Click(object sender, EventArgs e)
        {
            string keyword = supplierCompSearchBox.Text.Trim();
            if (!CheckKeyword(keyword))
                return;

            if (findSupplierCompIDRadioButton.Checked)
            {
                SearchById(supplierCompDataGridView, "supplier_comp",
                    "comp_id", keyword, "거래처 ID");
            }
            else if (findSupplierCompNameRadioButton.Checked)
            {
                SearchByText(supplierCompDataGridView,
                    @"SELECT * FROM supplier_comp
                      WHERE comp_name LIKE :keyword
                      ORDER BY comp_id", keyword);
            }
            else
            {
                MessageBox.Show("검색 조건을 선택해 주세요.");
            }
        }

        private void supplierCompIDTextBox_TextChanged(object sender, EventArgs e) { UpdateSupplierButtonState(); }
        private void supplierCompNameTextBox_TextChanged(object sender, EventArgs e) { UpdateSupplierButtonState(); }
        private void supplierCompPresTextBox_TextChanged(object sender, EventArgs e) { UpdateSupplierButtonState(); }
        private void supplierCompNumberTextBox_TextChanged(object sender, EventArgs e) { UpdateSupplierButtonState(); }
        private void supplierCompAdressTextBox_TextChanged(object sender, EventArgs e) { UpdateSupplierButtonState(); }

        private void supplierCompAddButton_Click(object sender, EventArgs e)
        {
            if (!IsSupplierInputValid())
            {
                MessageBox.Show("모든 항목을 올바르게 입력해 주세요.");
                return;
            }

            string sql = @"
        INSERT INTO supplier_comp
        (comp_id, comp_name, comp_pres, comp_number, comp_adress)
        VALUES
        (:compId, :compName, :compPres, :compNumber, :compAdress)";

            OracleParameter[] parameters =
            {
                new OracleParameter("compId", OracleDbType.Int32)
                    { Value = int.Parse(supplierCompIDTextBox.Text) },
                new OracleParameter("compName", OracleDbType.Varchar2)
                    { Value = supplierCompNameTextBox.Text.Trim() },
                new OracleParameter("compPres", OracleDbType.Varchar2)
                    { Value = supplierCompPresTextBox.Text.Trim() },
                new OracleParameter("compNumber", OracleDbType.Varchar2)
                    { Value = supplierCompNumberTextBox.Text.Trim() },
                new OracleParameter("compAdress", OracleDbType.Varchar2)
                    { Value = supplierCompAdressTextBox.Text.Trim() }
            };

            ExecuteAdminCommand(sql, parameters, "거래처가 추가되었습니다.",
                LoadSupplierData, ClearSupplierInput);
        }

        private void supplierCompModifyButton_Click(object sender, EventArgs e)
        {
            if (!IsSupplierInputValid())
            {
                MessageBox.Show("모든 항목을 올바르게 입력해 주세요.");
                return;
            }

            string sql = @"
        UPDATE supplier_comp
        SET comp_name = :compName,
            comp_pres = :compPres,
            comp_number = :compNumber,
            comp_adress = :compAdress
        WHERE comp_id = :compId";

            OracleParameter[] parameters =
            {
                new OracleParameter("compName", OracleDbType.Varchar2)
                    { Value = supplierCompNameTextBox.Text.Trim() },
                new OracleParameter("compPres", OracleDbType.Varchar2)
                    { Value = supplierCompPresTextBox.Text.Trim() },
                new OracleParameter("compNumber", OracleDbType.Varchar2)
                    { Value = supplierCompNumberTextBox.Text.Trim() },
                new OracleParameter("compAdress", OracleDbType.Varchar2)
                    { Value = supplierCompAdressTextBox.Text.Trim() },
                new OracleParameter("compId", OracleDbType.Int32)
                    { Value = int.Parse(supplierCompIDTextBox.Text) }
            };

            ExecuteAdminCommand(sql, parameters, "거래처가 수정되었습니다.",
                LoadSupplierData, ClearSupplierInput);
        }

        private void supplierCompDeleteButton_Click(object sender, EventArgs e)
        {
            if (!IsSupplierIdValid())
            {
                MessageBox.Show("삭제할 거래처를 선택해 주세요.");
                return;
            }

            DialogResult confirm = MessageBox.Show(
                "정말 해당 거래처를 삭제하시겠습니까?",
                "거래처 삭제",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes)
                return;

            string sql = "DELETE FROM supplier_comp WHERE comp_id = :compId";

            OracleParameter[] parameters =
            {
                new OracleParameter("compId", OracleDbType.Int32)
                    { Value = int.Parse(supplierCompIDTextBox.Text) }
            };

            ExecuteAdminCommand(sql, parameters, "거래처가 삭제되었습니다.",
                LoadSupplierData, ClearSupplierInput);
        }
        // ==========================================
        // 디자이너 연결용 메서드 (물품 / 물품분류)
        // ==========================================

        private void productSearchBox_TextChanged(object sender, EventArgs e) { }

        private void productIDTextBox_TextChanged(object sender, EventArgs e) { UpdateProductButtonState(); }
        private void productNameTextBox_TextChanged(object sender, EventArgs e) { UpdateProductButtonState(); }
        private void productAmountTextBox_TextChanged(object sender, EventArgs e) { UpdateProductButtonState(); }
        private void productCategorycomboBox_SelectedIndexChanged(object sender, EventArgs e) { UpdateProductButtonState(); }
        private void productLocationComboBox_SelectedIndexChanged(object sender, EventArgs e) { UpdateProductButtonState(); }

        private void productCategorySearchBox_TextChanged(object sender, EventArgs e) { }

        private void productCategoryIDTextBox_TextChanged(object sender, EventArgs e) { UpdateProductCategoryButtonState(); }
        private void productCategoryNameTextBox_TextChanged(object sender, EventArgs e) { UpdateProductCategoryButtonState(); }

        // ==========================================
        // 디자이너 연결용 메서드 (검색 라디오버튼)
        // ==========================================

        private void findProductIDRadioButton_CheckedChanged(object sender, EventArgs e) { }
        private void findProductNameRadioButton_CheckedChanged(object sender, EventArgs e) { }

        private void findProductCategoryIDRadioButton_CheckedChanged(object sender, EventArgs e) { }
        private void findProductCategoryNameRadioButton_CheckedChanged(object sender, EventArgs e) { }

        private void findStorageLocationIDRadioButton_CheckedChanged(object sender, EventArgs e) { }
        private void findStorageLocationNameRadioButton_CheckedChanged(object sender, EventArgs e) { }

        private void findRequestIDRadioButton_CheckedChanged(object sender, EventArgs e) { }
        private void findRequestProductRadioButton_CheckedChanged(object sender, EventArgs e) { }
        private void findRequestDateRadioButton_CheckedChanged(object sender, EventArgs e) { }

        private void findpurchaseOrderIDRadioButton_CheckedChanged(object sender, EventArgs e) { }
        private void findpurchaseOrderProductRadioButton_CheckedChanged(object sender, EventArgs e) { }
        private void findpurchaseOrderDateRadioButton_CheckedChanged(object sender, EventArgs e) { }

        private void findReceiptIDRadioButton_CheckedChanged(object sender, EventArgs e) { }
        private void findReceiptDateRadioButton_CheckedChanged(object sender, EventArgs e) { }

        private void findDisposalProductIDRadioButton_CheckedChanged(object sender, EventArgs e) { }
        private void findDisposalProductDateRadioButton_CheckedChanged(object sender, EventArgs e) { }

        private void findDepartmentIDRadioButton_CheckedChanged(object sender, EventArgs e) { }
        private void findDepartmentNameRadioButton_CheckedChanged(object sender, EventArgs e) { }

        private void findSupplierCompIDRadioButton_CheckedChanged(object sender, EventArgs e) { }
        private void findSupplierCompNameRadioButton_CheckedChanged(object sender, EventArgs e) { }

        private void logoutBtn_Click(object sender, EventArgs e)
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