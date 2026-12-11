using System.ComponentModel.DataAnnotations;
using Helpdesk.Application.DTO.Common;
using Helpdesk.Domain.Enums;

namespace Helpdesk.Application.DTO.Tickets;

/// <summary>Filtros, búsqueda, orden y paginación del listado de tickets.</summary>
public class TicketQueryParameters
{
    public const int MaxPageSize = 100;

    /// <summary>Filtra por estado.</summary>
    [EnumDataType(typeof(TicketStatusEnum), ErrorMessage = "El valor de {0} no es válido.")]
    public TicketStatusEnum? Status { get; init; }

    /// <summary>Filtra por prioridad.</summary>
    [EnumDataType(typeof(TicketPriorityEnum), ErrorMessage = "El valor de {0} no es válido.")]
    public TicketPriorityEnum? Priority { get; init; }

    /// <summary>Texto a buscar en título o descripción, sin distinguir mayúsculas.</summary>
    [StringLength(200, ErrorMessage = "El campo {0} admite como máximo {1} caracteres.")]
    public string? Q { get; init; }

    /// <summary>Número de página, desde 1.</summary>
    [Range(1, int.MaxValue, ErrorMessage = "El campo {0} debe ser mayor o igual a 1.")]
    public int Page { get; init; } = 1;

    /// <summary>Tamaño de página, de 1 a 100.</summary>
    [Range(1, MaxPageSize, ErrorMessage = "El campo {0} debe estar entre {1} y {2}.")]
    public int PageSize { get; init; } = 10;

    /// <summary>Campo de orden: createdAt, priority, status o title.</summary>
    [EnumDataType(typeof(TicketSortFieldEnum), ErrorMessage = "El valor de {0} no es válido.")]
    public TicketSortFieldEnum SortBy { get; init; } = TicketSortFieldEnum.CreatedAt;

    /// <summary>Dirección de orden: asc o desc.</summary>
    [EnumDataType(typeof(SortDirection), ErrorMessage = "El valor de {0} no es válido.")]
    public SortDirection SortDir { get; init; } = SortDirection.Desc;
}
