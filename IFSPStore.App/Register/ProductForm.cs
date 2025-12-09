using IFSPStore.App.Base;
using IFSPStore.App.ViewModel;
using IFSPStore.Domain.Base;
using IFSPStore.Domain.Entities;
using IFSPStore.Service.Validators;
using System;

namespace IFSPStore.App.Register
{
    public partial class ProductForm : BaseForm
    {
        private readonly IBaseService<Product> _productService;
        private readonly IBaseService<Category> _categoryService;
        private List<ProductViewModel>? products;

        public ProductForm(IBaseService<Product> productService, IBaseService<Category> categoryService)
        {
            _productService = productService;
            _categoryService = categoryService;
            InitializeComponent();
            LoadCategories();
        }

        private void LoadCategories()
        {
            var categories = _categoryService.Get<CategoryViewModel>().ToList();
            txtCategory.ValueMember = "Id";
            txtCategory.DisplayMember = "Name";
            txtCategory.DataSource = categories;

            if (categories.Any())
                txtCategory.SelectedIndex = 0;
        }

        private void FormToObject(Product product)
        {
            if (product == null)
                throw new Exception("Produto inválido.");

            product.Name = txtName.Text;
            product.Price = decimal.Parse(txtPrice.Text);
            product.Quantity = int.Parse(txtQuantity.Text);
            product.PurchaseDate = DateTime.Now;
            product.SalesUnit = txtSalesUnit.Text;

            if (txtCategory.SelectedValue == null)
                throw new Exception("Selecione uma categoria.");

            if (!int.TryParse(txtCategory.SelectedValue.ToString(), out int idCategory))
                throw new Exception("Categoria inválida.");

            var category = _categoryService.GetById<Category>(idCategory);

            if (category == null)
                throw new Exception("Categoria não encontrada.");

            product.Category = category;
        }

        protected override void Save()
        {
            try
            {
                if (IsEditMode)
                {
                    if (!int.TryParse(txtId.Text, out int id) || id <= 0)
                        throw new Exception("ID inválido.");

                    var product = _productService.GetById<Product>(id);

                    if (product == null)
                        throw new Exception("Produto não encontrado.");

                    FormToObject(product);
                    _productService.Update<Product, Product, ProductValidator>(product);
                }
                else
                {
                    var product = new Product();
                    FormToObject(product);
                    _productService.Add<Product, Product, ProductValidator>(product);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, @"IFSP Store", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        protected override void Delete(int id)
        {
            try
            {
                _productService.Delete(id);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, @"IFSP Store", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        protected override void PopulateGrid()
        {
            products = _productService.Get<ProductViewModel>().ToList();
            dataGridViewList.DataSource = products;
            dataGridViewList.Columns["Name"]!.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            dataGridViewList.Columns["IdCategory"]!.Visible = false;
        }

        protected override void GridToForm(DataGridViewRow? record)
        {
            if (record == null) return;

            txtId.Text = record.Cells["Id"].Value?.ToString();
            txtName.Text = record.Cells["Name"].Value?.ToString();
            txtPrice.Text = record.Cells["Price"].Value?.ToString();
            txtQuantity.Text = record.Cells["Quantity"].Value?.ToString();
            txtSalesUnit.Text = record.Cells["SalesUnit"].Value?.ToString();

            if (record.Cells["IdCategory"].Value != null)
                txtCategory.SelectedValue = Convert.ToInt32(record.Cells["IdCategory"].Value);
        }
    }
}
