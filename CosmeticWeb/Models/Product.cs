using CosmeticWeb.Helpers;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CosmeticWeb.Models
{
    public class Product
    {
        #region Id e produktit
        [Key]
        public Guid Id { get; set; }
        #endregion

        #region Emri produktit
        [Required(ErrorMessage = "Product name is required")]
        [StringLength(maximumLength: 70, MinimumLength = 3)]
        public string? Name { get; set; }
        #endregion

        #region Sasia ne magazine (Stoku)
        [Required(ErrorMessage = "Stock quantity is required")]
        [Range(0, 99999, ErrorMessage = "Stock cannot be negative")]
        [Display(Name = "Gjendja ne Stok")]
        public int StockQuantity { get; set; }
        #endregion

        #region Cmimi produktit
        [RegularExpression(@"^\d+.\d{0,2}$", ErrorMessage = "Has to be decimal with two decimal points")]
        [Range(0, 2000, ErrorMessage = "The maximum possible value should be upto 5 digits")]
        [Required(ErrorMessage = "Product price is required")]
        [DataType(DataType.Currency)]
        public decimal Price { get; set; }
        #endregion

        #region Cmimi i meparshem i produktit
        [RegularExpression(@"^\d+.\d{0,2}$", ErrorMessage = "Has to be decimal with two decimal points")]
        [Range(0, 2000, ErrorMessage = "The maximum possible value should be upto 5 digits")]
        [Required(ErrorMessage = "Product previous price is required")]
        [Display(Name = " Previous price ")]
        [DataType(DataType.Currency)]
        public decimal PreviousPrice { get; set; }
        #endregion

        #region Pershkrimi per produktin
        [Required(ErrorMessage = "Product description is required")]
        [DataType(DataType.MultilineText)]
        public string? Description { get; set; }
        #endregion

        #region Rating i produktit
        [Required(ErrorMessage = "Vlerësimi (Rating) është i detyrueshëm")]
        [Display(Name = "Rating")]
        [Range(1.0, 5.0, ErrorMessage = "Vlerësimi duhet të jetë midis 1 dhe 5 (p.sh 4.5)")]
        public double Rating { get; set; }
        #endregion

        #region Data kur ky produkt eshte krijuar
        public DateTime CreatedAt { get; set; }
        #endregion

        #region Data kur ky produkt eshte modifikuar
        public DateTime ModifiedAt { get; set; }
        #endregion

        #region Pathi i imazhit te produktit
        public string? Image { get; set; }
        #endregion

        #region File i imazhit, nuk ruhet ne database
        [NotMapped]
        [ImageFileValidation]
        [Required(ErrorMessage = "Image file is required")]
        public IFormFile? ImageFile { get; set; }
        #endregion

        #region Lidhja e dy tabelave Produkt -> kategori me id e kategorise
        public Guid CategoryId { get; set; }
        public virtual Category? Category { get; set; }
        #endregion
    }
}