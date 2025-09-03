using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GoMartApplication
{
    public partial class AddProduct : Form
    {
        DBConnect dbCon = new DBConnect();
        public AddProduct()
        {
            InitializeComponent();
        }

        private void AddProduct_Load(object sender, EventArgs e)
        {
            BindCategory();
            BindProductList();
            lblProdID.Visible = false;
            btnUpdate.Visible = false;
            btnDelete.Visible = false;
            btnAdd.Visible = true;
            SearchBy_Category();
        }

        private void SearchBy_Category()
        {
            string query = "SELECT CategoryID, CategoryName FROM tblCategory";
            SqlCommand cmd = new SqlCommand(query, dbCon.GetCon());
            dbCon.OpenCon();
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);
            cmbsearch.DataSource = dt;
            cmbsearch.DisplayMember = "CategoryName";
            cmbsearch.ValueMember = "CategoryID";
            dbCon.CloseCon();
        }

        private void BindCategory()
        {
            string query = "SELECT CategoryID, CategoryName FROM tblCategory";
            SqlCommand cmd = new SqlCommand(query, dbCon.GetCon());
            dbCon.OpenCon();
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);
            cmbCategory.DataSource = dt;
            cmbCategory.DisplayMember = "CategoryName";
            cmbCategory.ValueMember = "CategoryID";
            dbCon.CloseCon();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(txtProdName.Text))
                {
                    MessageBox.Show("Please Enter Product name", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtProdName.Focus();
                    return;
                }
                if (string.IsNullOrEmpty(txtPrice.Text) || Convert.ToDecimal(txtPrice.Text) < 0)
                {
                    MessageBox.Show("Please Enter valid price", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtPrice.Focus();
                    return;
                }
                if (string.IsNullOrEmpty(txtQty.Text) || Convert.ToInt32(txtQty.Text) < 0)
                {
                    MessageBox.Show("Please Enter valid Quantity", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtQty.Focus();
                    return;
                }

                string checkQuery = "SELECT COUNT(*) FROM tblProduct WHERE ProdName = @ProdName AND ProdCatID = @ProdCatID";
                SqlCommand cmd = new SqlCommand(checkQuery, dbCon.GetCon());
                cmd.Parameters.AddWithValue("@ProdName", txtProdName.Text);
                cmd.Parameters.AddWithValue("@ProdCatID", cmbCategory.SelectedValue);
                dbCon.OpenCon();
                int count = (int)cmd.ExecuteScalar();
                dbCon.CloseCon();

                if (count > 0)
                {
                    MessageBox.Show("Product Name already exists", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtClear();
                    return;
                }

                string insertQuery = "INSERT INTO tblProduct (ProdName, ProdCatID, ProdPrice, ProdQty) VALUES (@ProdName, @ProdCatID, @ProdPrice, @ProdQty)";
                cmd = new SqlCommand(insertQuery, dbCon.GetCon());
                cmd.Parameters.AddWithValue("@ProdName", txtProdName.Text);
                cmd.Parameters.AddWithValue("@ProdCatID", cmbCategory.SelectedValue);
                cmd.Parameters.AddWithValue("@ProdPrice", Convert.ToDecimal(txtPrice.Text));
                cmd.Parameters.AddWithValue("@ProdQty", Convert.ToInt32(txtQty.Text));
                dbCon.OpenCon();
                int result = cmd.ExecuteNonQuery();
                dbCon.CloseCon();

                if (result > 0)
                {
                    MessageBox.Show("Product Inserted Successfully", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    txtClear();
                    BindProductList();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BindProductList()
        {
            try
            {
                string query = "SELECT * FROM tblProduct";
                SqlCommand cmd = new SqlCommand(query, dbCon.GetCon());
                dbCon.OpenCon();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dataGridView1.DataSource = dt;
                dbCon.CloseCon();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(lblProdID.Text) || string.IsNullOrEmpty(txtProdName.Text))
                {
                    MessageBox.Show("Please Enter ProductID and name", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtProdName.Focus();
                    return;
                }
                if (string.IsNullOrEmpty(txtPrice.Text) || Convert.ToDecimal(txtPrice.Text) < 0)
                {
                    MessageBox.Show("Please Enter valid price", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtPrice.Focus();
                    return;
                }
                if (string.IsNullOrEmpty(txtQty.Text) || Convert.ToInt32(txtQty.Text) < 0)
                {
                    MessageBox.Show("Please Enter valid quantity", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtQty.Focus();
                    return;
                }

                string updateQuery = "UPDATE tblProduct SET ProdName = @ProdName, ProdCatID = @ProdCatID, ProdPrice = @ProdPrice, ProdQty = @ProdQty WHERE ProdID = @ProdID";
                SqlCommand cmd = new SqlCommand(updateQuery, dbCon.GetCon());
                cmd.Parameters.AddWithValue("@ProdName", txtProdName.Text);
                cmd.Parameters.AddWithValue("@ProdCatID", cmbCategory.SelectedValue);
                cmd.Parameters.AddWithValue("@ProdPrice", Convert.ToDecimal(txtPrice.Text));
                cmd.Parameters.AddWithValue("@ProdQty", Convert.ToInt32(txtQty.Text));
                cmd.Parameters.AddWithValue("@ProdID", Convert.ToInt32(lblProdID.Text));
                dbCon.OpenCon();
                int result = cmd.ExecuteNonQuery();
                dbCon.CloseCon();

                if (result > 0)
                {
                    MessageBox.Show("Product Updated Successfully", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    txtClear();
                    BindProductList();
                }
                else
                {
                    MessageBox.Show("Updation Failed", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void txtClear()
        {
            txtProdName.Clear();
            txtPrice.Clear();
            txtQty.Clear();
        }

        private void dataGridView1_Click(object sender, EventArgs e)
        {
            try
            {
                btnUpdate.Visible = true;
                btnDelete.Visible = true;
                lblProdID.Visible = true;
                btnAdd.Visible = false;

                lblProdID.Text = dataGridView1.SelectedRows[0].Cells[0].Value.ToString();
                txtProdName.Text = dataGridView1.SelectedRows[0].Cells[1].Value.ToString();
                cmbCategory.SelectedValue = dataGridView1.SelectedRows[0].Cells[3].Value.ToString();
                txtPrice.Text = dataGridView1.SelectedRows[0].Cells[4].Value.ToString();
                txtQty.Text = dataGridView1.SelectedRows[0].Cells[5].Value.ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                if (lblProdID.Text == String.Empty)
                {
                    MessageBox.Show("Please select Product ID", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                if (lblProdID.Text != String.Empty)
                {
                    if (DialogResult.Yes == MessageBox.Show("Do You Want to Delete?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Warning))
                    {
                        SqlCommand cmd = new SqlCommand("DELETE FROM tblProduct WHERE ProdID = @ProdID", dbCon.GetCon());
                        cmd.Parameters.AddWithValue("@ProdID", Convert.ToInt32(lblProdID.Text));
                        dbCon.OpenCon();
                        int i = cmd.ExecuteNonQuery();
                        if (i > 0)
                        {
                            MessageBox.Show("Product Deleted Successfully...", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            txtClear();
                            BindProductList();
                            btnUpdate.Visible = false;
                            btnDelete.Visible = false;
                            btnAdd.Visible = true;
                            lblProdID.Visible = false;
                        }
                        else
                        {
                            MessageBox.Show("Delete failed...", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            txtClear();
                        }
                        dbCon.CloseCon();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void cmbsearch_SelectedIndexChanged(object sender, EventArgs e)
        {
            Searched_ProductList();
        }

        private void Searched_ProductList()
        {
            try
            {
                SqlCommand cmd = new SqlCommand("SELECT * FROM tblProduct WHERE ProdCatID = @ProdCatID", dbCon.GetCon());
                cmd.Parameters.AddWithValue("@ProdCatID", cmbsearch.SelectedValue);
                dbCon.OpenCon();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dataGridView1.DataSource = dt;
                dbCon.CloseCon();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Searched_ProductList();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            BindProductList();
        }
    }
}
