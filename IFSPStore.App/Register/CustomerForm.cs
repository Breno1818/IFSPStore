using IFSPStore.App.Base;
using IFSPStore.App.ViewModel;
using IFSPStore.Domain.Base;
using IFSPStore.Domain.Entities;
using IFSPStore.Service.Validators;
using System;

namespace IFSPStore.App.Register
{
    public partial class CustomerForm : BaseForm
    {
        private readonly IBaseService<Customer> _customerService;
        private readonly IBaseService<City> _cityService;
        private List<CustomerViewModel>? customers;

        public CustomerForm(IBaseService<Customer> customerService, IBaseService<City> cityService)
        {
            _customerService = customerService;
            _cityService = cityService;
            InitializeComponent();
            LoadCities();
        }

        private void LoadCities()
        {
            var cities = _cityService.Get<CityViewModel>().ToList();

            txtCity.ValueMember = "Id";
            txtCity.DisplayMember = "NameState";
            txtCity.DataSource = cities;

            if (cities.Any())
                txtCity.SelectedIndex = 0;
        }

        private void FormToObject(Customer customer)
        {
            if (customer == null)
                throw new Exception("Cliente inválido.");

            customer.Name = txtName.Text;
            customer.Address = txtAddress.Text;
            customer.Document = txtDocument.Text;
            customer.District = txtDistrict.Text;

            if (txtCity.SelectedValue == null)
                throw new Exception("Selecione uma cidade.");

            if (!int.TryParse(txtCity.SelectedValue.ToString(), out int idCity))
                throw new Exception("Cidade inválida.");

            var city = _cityService.GetById<City>(idCity);

            if (city == null)
                throw new Exception("Cidade não encontrada.");

            customer.City = city;
        }

        protected override void Save()
        {
            try
            {
                if (IsEditMode)
                {
                    if (!int.TryParse(txtId.Text, out int id) || id <= 0)
                        throw new Exception("ID inválido.");

                    var customer = _customerService.GetById<Customer>(id);

                    if (customer == null)
                        throw new Exception("Cliente não encontrado.");

                    FormToObject(customer);
                    _customerService.Update<Customer, Customer, CustomerValidator>(customer);
                }
                else
                {
                    var customer = new Customer();
                    FormToObject(customer);
                    _customerService.Add<Customer, Customer, CustomerValidator>(customer);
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
                _customerService.Delete(id);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, @"IFSP Store", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        protected override void PopulateGrid()
        {
            customers = _customerService.Get<CustomerViewModel>().ToList();
            dataGridViewList.DataSource = customers;
            dataGridViewList.Columns["Name"]!.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            dataGridViewList.Columns["IdCity"]!.Visible = false;
        }

        protected override void GridToForm(DataGridViewRow? record)
        {
            if (record == null) return;

            txtId.Text = record.Cells["Id"].Value?.ToString();
            txtName.Text = record.Cells["Name"].Value?.ToString();
            txtAddress.Text = record.Cells["Address"].Value?.ToString();
            txtDocument.Text = record.Cells["Document"].Value?.ToString();
            txtDistrict.Text = record.Cells["District"].Value?.ToString();

            if (record.Cells["IdCity"].Value != null)
                txtCity.SelectedValue = Convert.ToInt32(record.Cells["IdCity"].Value);
        }
    }
}
