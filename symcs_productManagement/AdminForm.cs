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
        public AdminForm()
        {
            InitializeComponent();

            LoadProductData();
            LoadCategoryData();
            LoadStorageLocationData();
            LoadRequestData();
            LoadPurchaseOrderData();
            LoadReceiptData();
            LoadDisposalData();
            LoadDepartmentData();
            LoadSupplierData();
        }
        private void LoadProductData()
        {
            DbManager db = new DbManager();

            string sql = @"
                    SELECT
                        p.product_id AS 물품번호,
                        p.product_name AS 물품명,
                        p.product_quantity AS 수량,
                        c.category_name AS 분류,
                        s.location_name AS 보관위치
                    FROM product p
                    JOIN product_category c
                        ON p.category_id = c.category_id
                    JOIN storage_location s
                        ON p.location_id = s.location_id
                    ORDER BY p.product_id
                ";  

                try
                {
                    productDataGridView.DataSource = db.GetData(sql);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
        }

        // 물품분류관리
        private void LoadCategoryData()
        {
            DbManager db = new DbManager();
            string sql = "SELECT * FROM product_category ORDER BY category_id";

            try
            {
                // 아래 DataGridView 이름은 디자이너에서 확인 필요
                productCategoryDataGridView.DataSource = db.GetData(sql);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        // 보관위치관리
        private void LoadStorageLocationData()
        {
            DbManager db = new DbManager();
            string sql = "SELECT * FROM storage_location ORDER BY location_id";

            try
            {
                storageLocationDataGridView.DataSource = db.GetData(sql);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        // 신청관리
        private void LoadRequestData()
        {
            DbManager db = new DbManager();
            string sql = "SELECT * FROM request ORDER BY request_id";

            try
            {
                requestDataGridView.DataSource = db.GetData(sql);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        // 발주관리
        private void LoadPurchaseOrderData()
        {
            DbManager db = new DbManager();
            string sql = "SELECT * FROM purchase_order ORDER BY order_id";

            try
            {
                purchaseOrderDataGridView.DataSource = db.GetData(sql);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        // 입고관리
        private void LoadReceiptData()
        {
            DbManager db = new DbManager();
            string sql = "SELECT * FROM receipt ORDER BY receipt_id";

            try
            {
                receiptDataGridView.DataSource = db.GetData(sql);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        // 폐기관리
        private void LoadDisposalData()
        {
            DbManager db = new DbManager();
            string sql = "SELECT * FROM disposal_product ORDER BY dispose_id";

            try
            {
                disposalProductDataGridView.DataSource = db.GetData(sql);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        // 부서관리
        private void LoadDepartmentData()
        {
            DbManager db = new DbManager();
            string sql = "SELECT * FROM department ORDER BY dept_id";

            try
            {
                departmentDataGridView.DataSource = db.GetData(sql);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        // 업체관리
        private void LoadSupplierData()
        {
            DbManager db = new DbManager();
            string sql = "SELECT * FROM supplier_comp ORDER BY comp_id";

            try
            {
                supplierCompDataGridView.DataSource = db.GetData(sql);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }


        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void tabPage2_Click(object sender, EventArgs e)
        {

        }

        private void tabControl1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void dataGridView2_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void productDataGridView_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void storageLocationDataGridView_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void requestDataGridView_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void purchaseOrderDataGridView_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void receiptDataGridView_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void disposalProductDataGridView_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void departmentDataGridView_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void supplierCompDataGridView_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
