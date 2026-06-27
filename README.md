# SuperHero


# Patrones que se repiten igual en los 3
CommandService (interfaz) — idéntico en todos:
csharppublic interface IXxxCommandService {
    Task<Result<Xxx, CreateXxxError>> HandleAsync(CreateXxxCommand command, CancellationToken ct = default);
    // O más simple como en Hertz/SuperHero:
    Task<Xxx?> Handle(CreateXxxCommand command);
}
# Controller — todos usan el mismo patrón con try/catch:
csharp[HttpPost]
public async Task<IActionResult> CreateXxx([FromBody] CreateXxxResource resource) {
    try {
        var command = XxxAssembler.ToCommandFromResource(resource);
        var entity = await commandService.Handle(command);
        return StatusCode(201, XxxAssembler.ToResourceFromEntity(entity));
    } catch (Exception ex) {
        return BadRequest(new { message = ex.Message });
    }
}
# Assemblers — siempre estáticos, siempre igual estructura:
csharppublic static class CreateXxxCommandFromResourceAssembler {
    public static CreateXxxCommand ToCommandFromResource(CreateXxxResource r) => new(...);
}
public static class XxxResourceFromEntityAssembler {
    public static XxxResource ToResourceFromEntity(Xxx e) => new(...);
}
