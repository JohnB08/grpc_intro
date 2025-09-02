using Microsoft.AspNetCore.Mvc;
using NplService;
using System.Runtime.InteropServices;

namespace grpc_client_web_api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    /* Vi kan injecte vår service på samme måte som andre services via dependencyinjection */
    public class EmbeddingController(EmbeddingService.EmbeddingServiceClient client) : ControllerBase
    {
        [HttpGet()]
        public async Task<IActionResult> EmbedText([FromQuery] string text)
        {
            var req = new EmbedRequest();
            req.Texts.Add(text);
            var res = await client.EmbedAsync(req);

            /* Her bruker vi et neat lite memorymarshalling triks, som er tilgjengelig fra .NET 9 ++
            Vi legger alle bytes vi motar som et span, før vi marshaller de om til et array av floats, som vi kan bruke videre som en vector i f.eks en vektordatabase. */
            var bytes = res.Data.Span;
            var floats = MemoryMarshal.Cast<byte, float>(bytes);
            return Ok(floats.ToArray());
        }

    }
}