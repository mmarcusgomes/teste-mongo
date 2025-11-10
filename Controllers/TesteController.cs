using Microsoft.AspNetCore.Mvc;
using MongoDB.Bson;
using MongoDB.Driver;

namespace TesteMongo.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TesteController : ControllerBase
    {
        private readonly EntidadeTesteRepository _repository;
        private static Random _random = new Random();
        public TesteController(EntidadeTesteRepository repository)
        {
            _repository = repository;
        }



        [HttpGet("obter")]
        public async Task<IActionResult> Obter()
        {
            //Usa o indice composto
            //var filter = Builders<EntidadeTeste>.Filter.Where(d => (d.UnidadeId == 678 || d.UnidadeId == 777) && d.Ativo == false);

            //var filter = Builders<EntidadeTeste>.Filter.ElemMatch(x => x.Indices, d => ("UnidadeId678" || "UnidadeId777") && "Ativofalse");

            //As unidades rodam no indice mas o ativo no FETCH isso por causa do $eq + $in
            //var unidadeFilter = Builders<EntidadeTeste>.Filter.AnyIn(
            //     "IndicesFiltro",
            //     new[] { "UnidadeId|678", "UnidadeId|777" }
            // );

            //var ativoFilter = Builders<EntidadeTeste>.Filter.AnyEq(
            //    "IndicesFiltro",
            //    "Ativo|False"
            //);

            //// Combina com AND
            //var filter = Builders<EntidadeTeste>.Filter.And(unidadeFilter, ativoFilter);


            var unidadesIds = new List<int>() { 687, 777 };
            var filter = Builders<EntidadeTeste>.Filter.Where(d => unidadesIds.Contains(d.UnidadeId) && d.Ativo == false && d.Nome == "Nome 1");




            //var f1 = Builders<EntidadeTeste>.Filter.ElemMatch(
            //    x => x.Indices,
            //    att => att.k == "UnidadeId" && att.v.Equals(678)
            //);

            //var f2 = Builders<EntidadeTeste>.Filter.ElemMatch(
            //    x => x.Indices,
            //    att => att.k == "Ativo" && att.v.Equals(true)
            //);

            //var filter = Builders<EntidadeTeste>.Filter.And(f1, f2);







            //var filter = Builders<EntidadeTeste>.Filter.Or(
            //    Builders<EntidadeTeste>.Filter.ElemMatch(d => d.Indices, x => x.k == nameof(EntidadeTeste.UnidadeId) && (int)x.v == 678),
            //    Builders<EntidadeTeste>.Filter.ElemMatch(d => d.Indices, x => x.k == nameof(EntidadeTeste.UnidadeId) && (int)x.v == 777),
            //    Builders<EntidadeTeste>.Filter.ElemMatch(d => d.Indices, x => x.k == nameof(EntidadeTeste.Ativo) && (bool)x.v == true)
            //);

            //Paga o filter abaixo 
            //| Situação                                          | Impacto                                                |
            //| ------------------------------------------------- | ------------------------------------------------------ |
            //| `IXSCAN` com `indexBounds` definidos e seletivos  | Consulta rápida, poucas chaves e documentos examinados |
            //| `IXSCAN` com `indexBounds` vazios ou muito amplos | Escaneamento quase completo do índice, menos eficiente |

            //Não retorna nao pode estar no mesmo ElemMatch
            //var filter = Builders<EntidadeTeste>.Filter.Or(
            //    Builders<EntidadeTeste>.Filter.ElemMatch(d => d.Indices,
            //    x => (x.k == nameof(EntidadeTeste.UnidadeId)
            //    &&
            //        (
            //            (int)x.v == 678 || (int)x.v == 777
            //        ))
            //    &&
            //        (
            //            x.k == nameof(EntidadeTeste.Ativo) && (bool)x.v == false
            //        )
            //    )
            //    //,
            //    //Builders<EntidadeTeste>.Filter.ElemMatch(d => d.Indices, x => x.k == nameof(EntidadeTeste.Ativo) && (bool)x.v == true)
            //);

            //Jeito "correto" o index é aplicado somente nas unidades
            //var filter = Builders<EntidadeTeste>.Filter.And(
            //    Builders<EntidadeTeste>.Filter.ElemMatch(d => d.Indices,
            //        x => x.k == nameof(EntidadeTeste.UnidadeId) && ((int)x.v == 678 || (int)x.v == 777)
            //    ),
            //    Builders<EntidadeTeste>.Filter.ElemMatch(d => d.Indices,
            //        x => x.k == nameof(EntidadeTeste.Ativo) && (bool)x.v == true
            //    )
            //);

            //Não foi bom, ele usa primeiro o text e dps o pela unidade, porem o de text é ~4s e o de unidade nao usa o index pq ta no FETCH
            //var filterKeyValue = Builders<EntidadeTeste>.Filter.ElemMatch(
            //    d => d.Indices,
            //    x => x.k == nameof(EntidadeTeste.UnidadeId) && ((int)x.v == 678 || (int)x.v == 777)
            //);              

            //10s +
            //var filter = Builders<EntidadeTeste>.Filter.Text("Cidade 5 \"UnidadeId:678\" \"UnidadeId:777\"");

            //Builders<EntidadeTeste>.Filter.Where(d =>
            //d)

            //var filter = Builders<EntidadeTeste>.Filter.And(
            //    Builders<EntidadeTeste>.Filter.In(d => d.IndicesFiltro, x => x.k == nameof(EntidadeTeste.Ativo) && (bool)x.v == true)


            //    Builders<EntidadeTeste>.Filter.ElemMatch(d => d.IndicesFiltro,
            //    x => ( "UnidadeId678" || "UnidadeId777"

            //        (
            //            (int)x.v == 678 || (int)x.v == 777
            //        ))
            //    &&
            //        (
            //            x.k == nameof(EntidadeTeste.Ativo) && (bool)x.v == false
            //        )
            //    )
            ////,
            ////Builders<EntidadeTeste>.Filter.ElemMatch(d => d.Indices, x => x.k == nameof(EntidadeTeste.Ativo) && (bool)x.v == true)
            //);

            //
            //var filter = Builders<EntidadeTeste>.Filter.Text("\"UnidadeId-678\" \"UnidadeId-777\"");

            //Desse jeito o ALL força tudo a rodar no indice // NAO FUNCIONA, o ativo ainda cai no FETCH, nao aceita in dentro do ALL
            //var filter = Builders<EntidadeTeste>.Filter.All(
            //    "IndicesFiltro",
            //    new BsonValue[]
            //    {
            //        "Ativo|False",
            //        new BsonDocument("$in", new BsonArray { "UnidadeId|678", "UnidadeId|777" })
            //    }
            //);

            //GPT diz q assim com as tags combinadas seria o mais rapido ate para milhoes de documento 1 ~ 3ms
            //var filter = Builders<EntidadeTeste>.Filter.Eq(
            //    "IndicesFiltro",
            //    "Ativo:False|UnidadeId:678"
            //);


            var result = await _repository.Obter(filter);

            return Ok(result);
        }



        [HttpGet("criarDados")]
        public async Task<IActionResult> CriarDados()
        {
            const int batchSize = 10000; // 10 mil por vez
            var listaBatch = new List<EntidadeTeste>(batchSize);

            await _repository.Limpar();

            for (int j = 1; j <= 1000; j++)
            {
                for (int i = 1; i <= 1000; i++)
                {
                    var obj = new EntidadeTeste
                    {
                        Nome = $"Nome {_random.Next(1, 10)}",
                        Cidade = $"Cidade {_random.Next(1, 10)}",
                        UnidadeId = i,
                        ControleId = _random.Next(1, 100000),
                        Ativo = i % 2 == 0,
                        Normas = GerarUnidades(),
                        Tuplas = CriarTuplas(),
                        DataCriacao = DateTime.Now.AddDays(-i)
                    };

                    obj.GerarDadosIndexados();
                    obj.IndiceFiltro();
                    //obj.IndicesCompostos = new List<IndicesCompostos> { new IndicesCompostos { UnidadeId = i, Ativo = i % 2 == 0 } };

                    listaBatch.Add(obj);

                    if (listaBatch.Count >= batchSize)
                    {
                        // Insere o batch e limpa a lista para o próximo lote
                        await _repository.InserirMany(listaBatch);
                        listaBatch.Clear();
                    }
                }
            }

            // Insere os últimos documentos restantes
            if (listaBatch.Count > 0)
                await _repository.InserirMany(listaBatch);

            await _repository.CriarIndices();

            Console.WriteLine("------------TERMINOU------------");
            return Ok();
        }


        private List<int> GerarUnidades()
        {
            var random = new Random();
            var numeros = new List<int>();

            for (int i = 1; i <= 10; i++)
            {
                numeros.Add(i);
            }

            return numeros;

        }

        private List<KeyValuePair<int, int>> CriarTuplas()
        {
            var lista = new List<KeyValuePair<int, int>>();
            for (int i = 0; i < 10; i++)
            {
                lista.Add(new KeyValuePair<int, int>(_random.Next(1, 10), _random.Next(10, 20)));
            }
            return lista;
        }

        static async Task MostrarExplain(string titulo, IMongoDatabase database, IMongoCollection<EntidadeTeste> collection, FilterDefinition<EntidadeTeste> filter)
        {
            var explainCommand = new BsonDocument
        {
            { "explain", new BsonDocument
                {
                    { "find", collection.CollectionNamespace.CollectionName },
                    //{ "filter", filter.Render(collection.DocumentSerializer, collection.Settings.SerializerRegistry) }
                }
            }
        };

            var result = await database.RunCommandAsync<BsonDocument>(explainCommand);

            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine($"\n=== {titulo} ===");
            Console.ResetColor();

            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine(result.ToJson(new MongoDB.Bson.IO.JsonWriterSettings { Indent = true }));
            Console.ResetColor();
        }
    }
}
