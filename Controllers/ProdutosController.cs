using ControleDeMercadinho.Data;
using ControleDeMercadinho.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace MvcProdutoApp.Controllers
{
    public class ProdutosController : Controller
    {
        private readonly AppDbContext _context;

        public ProdutosController(AppDbContext context)
        {
            _context = context;
        }


        public IActionResult Index()
        {
            var produtos = _context.Produtos
                .Include(p => p.Categoria)
                .Include(p => p.Fornecedor)
                .ToList();

            return View(produtos);
        }

        public IActionResult Create()
        {
            ViewData["CategoriaID"] = new SelectList(_context.Categorias.ToList(), "Id", "Nome");
            ViewData["FornecedorID"] = new SelectList(_context.Fornecedores.ToList(), "Id", "Nome");
            return View();
        }

        [HttpPost]


        public IActionResult Create(Produto produto)
        {
            if (ModelState.IsValid)
            {
                _context.Produtos.Add(produto);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }

            return View(produto);
        }


        public IActionResult Edit(int id)
        {
            ViewData["CategoriaId"] = new SelectList(_context.Categorias, "Id", "Nome");
            ViewData["FornecedorId"] = new SelectList(_context.Fornecedores, "Id", "Nome");
            var produto = _context.Produtos.Find(id);
            return View(produto);
        }

        [HttpPost]
        public IActionResult Edit(Produto produto)
        {
            _context.Produtos.Update(produto);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }

        public IActionResult Delete(int Id)
        {
            var produto = _context.Produtos.Find(Id);
            _context.Produtos.Remove(produto);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}