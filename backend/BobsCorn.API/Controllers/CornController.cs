using Microsoft.AspNetCore.Mvc;
using BobsCorn.API.Services;
using BobsCorn.API.DTOs;
using System.Text.RegularExpressions;

namespace BobsCorn.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CornController : ControllerBase
{
    private readonly IRateLimiterService _rateLimiter;
    private readonly ICornInventoryService _inventoryService;

    private static readonly Regex _validNameRegex = new(@"^[a-zA-Z\s]+$", RegexOptions.Compiled);

    public CornController(IRateLimiterService rateLimiter, ICornInventoryService inventoryService)
    {
        _rateLimiter = rateLimiter;
        _inventoryService = inventoryService;
    }

    [HttpPost("buy")]
    public IActionResult BuyCorn([FromQuery] string customerId)
    {
        //Validación de nulo/vacío
        if (string.IsNullOrWhiteSpace(customerId))
        {
            return BadRequest(new CornResponseDto 
            { 
                Success = false, 
                Message = "El ID del cliente es obligatorio.",
                Error = "MissingParameter"
            });
        }

        //Validación de formato (Solo A-Z)
        if (!_validNameRegex.IsMatch(customerId))
        {
            return BadRequest(new CornResponseDto 
            { 
                Success = false, 
                Message = "El ID solo puede contener letras de la A a la Z. No se permiten números ni caracteres especiales.",
                Error = "InvalidFormat"
            });
        }

        if (customerId.Length < 4)
        {
            return BadRequest(new CornResponseDto
            {
                Success = false,
                Message = "El ID del cliente debe tener al menos 4 caracteres.",
                Error = "InvalidFormat"
            });
        }

        //Verificar Rate Limiter
        if (!_rateLimiter.TryPurchase(customerId))
        {
            return StatusCode(429, new CornResponseDto 
            { 
                Success = false, 
                Message = "Demasiadas solicitudes.",
                Error = "Has alcanzado el límite de 1 maíz por minuto.",
                Item = "🌽⏳"
            });
        }

        //Procesar compra
        var newTotal = _inventoryService.AddCorn(customerId);

        return Ok(new CornResponseDto 
        { 
            Success = true,
            Message = "Compra exitosa!",
            Item = "🌽",
            TotalCorn = newTotal,
            CustomerId = customerId
        });
    }

    [HttpGet("inventory")]
    public IActionResult GetInventory([FromQuery] string customerId)
    {
        if (string.IsNullOrWhiteSpace(customerId))
        {
            return BadRequest(new CornResponseDto 
            { 
                Success = false, 
                Message = "El ID del cliente es obligatorio.",
                Error = "MissingParameter"
            });
        }

        if (!_validNameRegex.IsMatch(customerId))
        {
            return BadRequest(new CornResponseDto 
            { 
                Success = false, 
                Message = "Formato de ID inválido.",
                Error = "InvalidFormat"
            });
        }

        var balance = _inventoryService.GetBalance(customerId);

        return Ok(new CornResponseDto 
        { 
            Success = true,
            Message = "Inventario obtenido.",
            TotalCorn = balance,
            CustomerId = customerId
        });
    }

    [HttpGet("leaderboard")]
    public IActionResult GetLeaderboard()
    {
        var leaderboard = _inventoryService.GetAllCustomers();
        return Ok(leaderboard);
    }
}