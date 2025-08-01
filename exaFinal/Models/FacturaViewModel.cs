using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace exaFinal.Models
{
    public class FacturaViewModel
    {
        [Required(ErrorMessage = "El número de factura es requerido")]
        [Display(Name = "Número de Factura")]
        public string NumeroFactura { get; set; }

        [Required(ErrorMessage = "El cliente es requerido")]
        [Display(Name = "Cliente")]
        public int ClienteId { get; set; }

        [Display(Name = "Nombre del Cliente")]
        public string NombreCliente { get; set; }

        [Display(Name = "Dirección")]
        public string Direccion { get; set; }

        [Display(Name = "Teléfono")]
        public string Telefono { get; set; }

        [Display(Name = "Fecha")]
        [DataType(DataType.Date)]
        public DateTime Fecha { get; set; }

        [Required(ErrorMessage = "Debe agregar al menos un detalle a la factura")]
        public List<FacturaDetalleViewModel> Detalles { get; set; }

        [Required(ErrorMessage = "El total es requerido")]
        [Range(0.01, double.MaxValue, ErrorMessage = "El total debe ser mayor que cero")]
        [DataType(DataType.Currency)]
        public decimal Total { get; set; }

        [Required(ErrorMessage = "El IGV es requerido")]
        [Range(0, double.MaxValue, ErrorMessage = "El IGV no puede ser negativo")]
        [DataType(DataType.Currency)]
        public decimal IGV { get; set; }

        [Required(ErrorMessage = "El neto es requerido")]
        [Range(0.01, double.MaxValue, ErrorMessage = "El neto debe ser mayor que cero")]
        [DataType(DataType.Currency)]
        public decimal Neto { get; set; }

        public FacturaViewModel()
        {
            Detalles = new List<FacturaDetalleViewModel>();
            Fecha = DateTime.Now;
        }
    }

    public class FacturaDetalleViewModel
    {
        public int ProductoId { get; set; }

        [Required(ErrorMessage = "El nombre del producto es requerido")]
        public string NombreProducto { get; set; }

        [Required(ErrorMessage = "El precio es requerido")]
        [Range(0.01, double.MaxValue, ErrorMessage = "El precio debe ser mayor que cero")]
        [DataType(DataType.Currency)]
        public decimal Precio { get; set; }

        [Required(ErrorMessage = "La cantidad es requerida")]
        [Range(1, int.MaxValue, ErrorMessage = "La cantidad debe ser al menos 1")]
        public int Cantidad { get; set; }

        [Required(ErrorMessage = "El subtotal es requerido")]
        [Range(0.01, double.MaxValue, ErrorMessage = "El subtotal debe ser mayor que cero")]
        [DataType(DataType.Currency)]
        public decimal Subtotal { get; set; }
    }
}