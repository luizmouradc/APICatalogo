using APICatalogo.Models;
using AutoMapper;

namespace APICatalogo.DTOs.Mappings;

public class ProdutoDTOMappingProfile : Profile
{
    public ProdutoDTOMappingProfile()
    {
        // Mapeamento de produtos
        CreateMap<Produto, ProdutoDTO>()
            .ReverseMap()
            .ForMember(p => p.Categoria, opt => opt.Ignore());

        // Mapeamento de categorias
        CreateMap<Categoria, CategoriaDTO>()
            .ReverseMap()
            .ForMember(c => c.Produtos, opt => opt.Ignore());

        // Mapeamento de categorias com produtos
        CreateMap<Categoria, CategoriaProdutosDTO>();

        // Mapeamento para atualização parcial (PATCH)
        CreateMap<Produto, ProdutoDTOUpdateRequest>()
            .ReverseMap();

        // Mapeamento da resposta da atualização parcial
        CreateMap<Produto, ProdutoDTOUpdateResponse>();
    }
}