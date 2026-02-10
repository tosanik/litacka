namespace LitackaCardService.Models;

public sealed record CardResultDto(
    string CardNumber,
    string ValidUntil, // dd.M.yyyy bez nul (např. 28.2.2020)
    string State
);
