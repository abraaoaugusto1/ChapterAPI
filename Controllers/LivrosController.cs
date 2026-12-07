using ChapterAPI.Interfaces;
using ChapterAPI.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;

namespace ChapterAPI.Controllers
{
    [Produces("application/json")]
    [Route("api/[controller]")]
    [ApiController]
    public class LivrosController : ControllerBase
    {
        private readonly ILivroRepository _livroRepository;

        public LivrosController(ILivroRepository livroRepository)
        {
            _livroRepository = livroRepository;
        }

        /// <summary>
        /// Lista todos os livros
        /// </summary>
        [HttpGet]
        public IActionResult Listar()
        {
            try
            {
                return Ok(_livroRepository.Listar());
            }
            catch (Exception)
            {
                return BadRequest(new { message = "Erro ao listar os livros." });
            }
        }

        /// <summary>
        /// Busca um livro pelo Id
        /// </summary>
        [HttpGet("{id}")]
        public IActionResult BuscarPorId(int id)
        {
            try
            {
                Livro livro = _livroRepository.BuscarPorId(id);

                if (livro == null)
                    return NotFound(new { message = "Livro não encontrado." });

                return Ok(livro);
            }
            catch (Exception)
            {
                return BadRequest(new { message = "Erro ao buscar o livro." });
            }
        }

        /// <summary>
        /// Cadastra um novo livro
        /// </summary>
        [HttpPost]
        public IActionResult Cadastrar(Livro livro)
        {
            try
            {
                _livroRepository.Cadastrar(livro);
                return StatusCode(201, new { message = "Livro cadastrado com sucesso." });
            }
            catch (Exception)
            {
                return BadRequest(new { message = "Erro ao cadastrar o livro." });
            }
        }

        /// <summary>
        /// Atualiza um livro existente
        /// </summary>
        [HttpPut("{id}")]
        public IActionResult Atualizar(int id, Livro livro)
        {
            try
            {
                _livroRepository.Atualizar(id, livro);
                return StatusCode(204);
            }
            catch (Exception)
            {
                return BadRequest(new { message = "Erro ao atualizar o livro." });
            }
        }

        /// <summary>
        /// Deleta um livro (somente usuários autenticados)
        /// </summary>
        [Authorize]
        [HttpDelete("{id}")]
        public IActionResult Deletar(int id)
        {
            try
            {
                _livroRepository.Deletar(id);
                return StatusCode(204);
            }
            catch (Exception)
            {
                return BadRequest(new { message = "Erro ao deletar o livro." });
            }
        }
    }
}