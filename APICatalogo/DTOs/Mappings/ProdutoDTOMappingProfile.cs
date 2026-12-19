using APICatalogo.Models;
using AutoMapper;

namespace APICatalogo.DTOs.Mappings;

public class ProdutoDTOMappingProfile : Profile
{
    public ProdutoDTOMappingProfile()
    {
        CreateMap<Produto, ProdutoDTO>()
            .ReverseMap()
            .ForMember(p => p.Categoria, opt => opt.Ignore());

        CreateMap<Categoria, CategoriaDTO>()
            .ReverseMap()
            .ForMember(c => c.Produtos, opt => opt.Ignore());

        CreateMap<Categoria, CategoriaProdutosDTO>();
    }
}