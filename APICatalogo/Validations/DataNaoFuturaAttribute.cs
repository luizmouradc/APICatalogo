using System.ComponentModel.DataAnnotations;
namespace APICatalogo.Validations;
public sealed class DataNaoFuturaAttribute : ValidationAttribute
{
    public override bool IsValid(object? value) => value is DateTime data && data != default && data <= DateTime.Now;
}
