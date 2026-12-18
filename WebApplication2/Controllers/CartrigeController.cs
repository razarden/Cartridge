using ClassLibrary.Entities;
using Microsoft.AspNetCore.Mvc;
using WebApplication2.Services;


namespace WebApplication2.Controllers
{
    [ApiController]
    [Route("api/cartridge")]
    public class CartrigeController: ControllerBase
    {
        private readonly CartridgeService _service;
        public CartrigeController(CartridgeService service) 
        {
            _service = service;
        }
        [HttpGet]
        public async Task<IActionResult> GetAllCartrige() 
        {
            var cartriges = await _service.LoadData();
            return Ok(cartriges);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Cartriges cartridge)
        {
            await _service.CreateAsync(cartridge);
            return Ok();
        }

        [HttpGet("printers")]
        public async Task<IActionResult> GetPrinters()
        {
            return Ok(await _service.GetPrintersAsync());
        }

        [HttpPut]
        public async Task<IActionResult> Update([FromBody] Cartriges cartridge)
        {
            await _service.UpdateAsync(cartridge);
            return Ok();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            return await _service.DeleteAsync(id) ? Ok() : NotFound();
        }

        [HttpGet("stats")]
        public async Task<IActionResult> GetStats() 
        {
            var stats = await _service.GetCartridgeStats();
            return Ok(stats);
        }

        [HttpGet("printers-name")]
        public async Task<IActionResult> GetPrinterName() 
        {
            var names =  await _service.GetPrintersNameForCompatibility();
            return Ok(names);
        }
        [HttpGet("model")]
        public async Task<IActionResult> GetModel() 
        {
            var list = await _service.GetCartridgeModel();
            return Ok(list);
        }
    }
}
