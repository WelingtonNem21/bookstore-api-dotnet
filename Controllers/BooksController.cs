using GerenciarLivrosApi.Communication.Requests;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace GerenciarLivrosApi.Controllers
{
    public class BooksController : GerenciarLivrosBaseController
    {

        public static List<RequestLivrosJson> lista = new List<RequestLivrosJson>();

         [HttpPost]
         [ProducesResponseType(typeof(RequestLivrosJson), StatusCodes.Status201Created)]
         [ProducesResponseType(typeof(string), StatusCodes.Status400BadRequest)]
         public IActionResult Create([FromBody] RequestLivrosJson resquest)
         {

            if (string.IsNullOrWhiteSpace(resquest.title))
            {
                return BadRequest("Informe o nome do livro");
            }

            foreach (var item in lista)
            {
                if (item.title == resquest.title)
                {
                    return BadRequest("Livro ja esta cadastrando no array");
                }
            }
            int count = 0;

            for (int i = 0; i < resquest.title.Length; i++)
            {
                count++;
            }

            if (count < 2 || count > 200)
            {
                return BadRequest("O título deve ter entre 2 e 200 caracteres");
            }

            resquest.Id = lista.Count + 1;

            lista.Add(resquest);


            return Created(string.Empty, resquest);
         }


        [HttpGet]
        [ProducesResponseType(typeof(List<RequestLivrosJson>), StatusCodes.Status201Created)]
        public IActionResult GetAll()
        {

            return Ok(lista);
        }

        [HttpGet]
        [Route("{id}")]
        [ProducesResponseType(typeof(string), StatusCodes.Status200OK)]
        public IActionResult GetById([FromRoute] int id)
        {

            var listas = new List<RequestLivrosJson>();

            var objeto = lista.FirstOrDefault(l => l.Id == id);

            if(objeto == null)
            {
                return BadRequest("não foi localizando esse id");
            }

            foreach (var item in lista)
            {               

                if(id == item.Id)
                {
                    listas.Add(item);
                }
            }

            return Ok(listas);
        }

        [HttpDelete]
        [Route("{id}")]
        [ProducesResponseType(typeof(string), StatusCodes.Status200OK)]
        public IActionResult Delete([FromRoute] int id)
        {

           var objeto = lista.FirstOrDefault(l => l.Id == id);

            if (objeto == null)
            {
                return BadRequest("não foi localizando esse id");
            }


            if (objeto != null)
            {
                lista.Remove(objeto);
            }
                      

            return Ok("Foi deletando com sucesso");
        }

        [HttpPut]
        [Route("{id}")]
        [ProducesResponseType(typeof(string), StatusCodes.Status200OK)]
        public IActionResult Uptade([FromRoute] int id, [FromBody] RequestLivrosJson request)
        {

            var objeto = lista.FirstOrDefault(l => l.Id == id);

            
            if (objeto == null)
            {
                return BadRequest("não foi localizando esse id");
            }


            request.Id = objeto.Id;

            lista.Remove(objeto);
           
            lista.Add(request);


            return Created(string.Empty, request);
        }
    }
}
