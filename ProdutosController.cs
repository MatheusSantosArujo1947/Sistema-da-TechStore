using Microsoft.AspNetCore.Mvc;
using LojaEeletronicosAPI.Data;
using LojaEeletronicosAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace LojaEeletronicosAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProdutosController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ProdutosController(AppDbContext context)
        {
            _context = context;
        }

        // ==========================
        // GET: LISTAR PRODUTOS
        // ==========================
        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var produtos = await _context.Produtos.ToListAsync();
            return Ok(produtos);
        }

        // ==========================
        // GET POR ID
        // ==========================
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var produto = await _context.Produtos.FindAsync(id);

            if (produto == null)
                return NotFound();

            return Ok(produto);
        }

        // ==========================
        // POST: CRIAR PRODUTO
        // ==========================
        [HttpPost]
        public async Task<IActionResult> Post(Produto produto)
        {
            _context.Produtos.Add(produto);
            await _context.SaveChangesAsync();

            return Ok(produto);
        }

        // ==========================
        // PUT: EDITAR PRODUTO
        // ==========================
        [HttpPut("{id}")]
        public async Task<IActionResult> Put(int id, Produto produtoAtualizado)
        {
            var produto = await _context.Produtos.FindAsync(id);

            if (produto == null)
                return NotFound();

            produto.Nome = produtoAtualizado.Nome;
            produto.Descricao = produtoAtualizado.Descricao;
            produto.Preco = produtoAtualizado.Preco;
            produto.Quantidade = produtoAtualizado.Quantidade;
            produto.ImagemUrl = produtoAtualizado.ImagemUrl;

            await _context.SaveChangesAsync();

            return Ok(produto);
        }

        // ==========================
        // DELETE: REMOVER PRODUTO
        // ==========================
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var produto = await _context.Produtos.FindAsync(id);

            if (produto == null)
                return NotFound();

            _context.Produtos.Remove(produto);
            await _context.SaveChangesAsync();

            return Ok("Produto removido com sucesso");
        }
    }
}