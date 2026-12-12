using System.Security.Claims;
using KalaaBook.Application.Catalog.DTOs;
using KalaaBook.Application.Catalog.Interfaces;
using KalaaBook.Application.Common.Exceptions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace KalaaBook.Api.Controllers;

/// <summary>
/// Artist portfolio image upload and management endpoints.
/// </summary>
[ApiController]
[Route("api/v1/artist/portfolio")]
[Authorize(Roles = "Artist")]
public sealed class ArtistPortfolioController(IPortfolioService portfolioService) : ControllerBase
{
    /// <summary>
    /// Uploads a portfolio image (max 20 per profile, max 5 MB, jpg/jpeg/png/webp).
    /// </summary>
    [HttpPost]
    [Consumes("multipart/form-data")]
    [ProducesResponseType(typeof(ArtistPortfolioImageDto), StatusCodes.Status201Created)]
    public async Task<ActionResult<ArtistPortfolioImageDto>> Upload(
        IFormFile file,
        [FromForm] string? caption,
        [FromForm] int displayOrder = 1,
        CancellationToken ct = default)
    {
        if (file is null || file.Length == 0)
            throw new BusinessRuleException("Image file is required.");

        await using var stream = file.OpenReadStream();
        var result = await portfolioService.UploadImageAsync(
            GetUserId(),
            stream,
            file.FileName,
            file.Length,
            caption,
            displayOrder,
            ct);

        return StatusCode(StatusCodes.Status201Created, result);
    }

    /// <summary>
    /// Soft-deletes a portfolio image.
    /// </summary>
    [HttpDelete("{imageId:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Delete(Guid imageId, CancellationToken ct)
    {
        await portfolioService.DeleteImageAsync(GetUserId(), imageId, ct);
        return NoContent();
    }

    /// <summary>
    /// Sets a portfolio image as the artist's cover image (used for WhatsApp share preview).
    /// </summary>
    [HttpPatch("{imageId:guid}/cover")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> SetCover(Guid imageId, CancellationToken ct)
    {
        await portfolioService.SetCoverImageAsync(GetUserId(), imageId, ct);
        return NoContent();
    }

    private Guid GetUserId()
    {
        var rawId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return Guid.TryParse(rawId, out var userId)
            ? userId
            : throw new UnauthorizedException("Invalid user token.");
    }
}
