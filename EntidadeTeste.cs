using MongoDB.Bson;
using MongoDB.Bson.Serialization;
using MongoDB.Driver;
using MongoDB.Driver.Linq;
using System.Reflection;

namespace TesteMongo
{
    public class EntidadeTeste
    {
        public ObjectId Id { get; set; }

        public string Nome { get; set; } = string.Empty;
        public string Cidade { get; set; } = string.Empty;
        public bool Ativo { get; set; }

        public int UnidadeId { get; set; }
        public int ControleId { get; set; }
        public DateTime DataCriacao { get; set; }
        public List<int> Normas { get; set; } = [];
        public List<KeyValuePair<int, int>> Tuplas { get; set; } = [];

        public List<ChaveValor> Indices { get; set; } = [];
        public List<string> IndicesFiltro { get; set; } = [];
        public List<string> IndicesFiltroText { get; set; } = [];



        public void GerarDadosIndexados()
        {
            var lista = new List<ChaveValor>();

            // Pega todas as propriedades públicas da classe
            var props = this.GetType()
                            .GetProperties(BindingFlags.Public | BindingFlags.Instance)
                            .Where(p => p.Name != nameof(EntidadeTeste)); // Evita recursão

            var indices = new[] { nameof(UnidadeId), nameof(ControleId), nameof(Ativo), nameof(Cidade), nameof(Nome) };

            foreach (var prop in props.Where(d => indices.Contains(d.Name)))
            {
                var valor = prop.GetValue(this);

                if (valor == null)
                    continue;

                // Se for lista/array, cria um item por valor
                if (valor is IEnumerable<object> enumerable && !(valor is string))
                {
                    foreach (var item in enumerable)
                    {
                        lista.Add(new ChaveValor
                        {
                            k = prop.Name,
                            v = item
                        });
                    }
                }
                else
                {
                    lista.Add(new ChaveValor
                    {
                        k = prop.Name,
                        v = valor
                    });
                }
            }

            Indices = lista;
        }

        public void IndiceFiltro()
        {
            var lista = new List<string>();

            // Pega todas as propriedades públicas da classe
            var props = this.GetType()
                            .GetProperties(BindingFlags.Public | BindingFlags.Instance)
                            .Where(p => p.Name != nameof(EntidadeTeste)); // Evita recursão

            var indices = new[] { nameof(UnidadeId), nameof(ControleId), nameof(Ativo), nameof(Cidade), nameof(Nome) };

            foreach (var prop in props.Where(d => indices.Contains(d.Name)))
            {
                var valor = prop.GetValue(this);

                if (valor == null)
                    continue;

                // Se for lista/array, cria um item por valor
                if (valor is IEnumerable<object> enumerable && !(valor is string))
                {
                    foreach (var item in enumerable)
                    {
                        lista.Add(string.Join("|", prop.Name, item.ToString()));
                    }
                }
                else
                {
                    lista.Add(string.Join("|", prop.Name, valor.ToString()));
                }
            }

            IndicesFiltro = lista;
            IndicesFiltroText = lista;
        }
    }

    public class IndicesCompostos
    {
        public int UnidadeId { get; set; }
        public bool Ativo { get; set; }
    }
    public class ChaveValor
    {
        public string k { get; set; }
        public object v { get; set; }
    }

    public class EntidadeTesteRepository
    {
        private readonly IMongoCollection<EntidadeTeste> _collection;

        public EntidadeTesteRepository(IMongoDatabase database)
        {
            _collection = database.GetCollection<EntidadeTeste>("EntidadeTeste");
        }

        public async Task<List<EntidadeTeste>> ObterTodos()
        {
            return await _collection.Find(_ => true).ToListAsync();

        }
        public async Task<List<EntidadeTeste>> Obter(FilterDefinition<EntidadeTeste> filter)
        {
            Console.Clear();

            var renderedFilter = filter.Render(
                new RenderArgs<EntidadeTeste>(
                    BsonSerializer.LookupSerializer<EntidadeTeste>(),
                    serializerRegistry: BsonSerializer.SerializerRegistry
                )
            );

            var explainCommand = new BsonDocument
            {
                { "explain", new BsonDocument
                    {
                        { "find", _collection.CollectionNamespace.CollectionName },
                        { "filter", renderedFilter },
                        //{ "limit", 100 }
                    }
                }
            };

            var explainResult = await _collection.Database.RunCommandAsync<BsonDocument>(explainCommand);

            Console.WriteLine("**************");
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine(explainResult.ToJson(new MongoDB.Bson.IO.JsonWriterSettings { Indent = true }));
            Console.ResetColor();

            var query = _collection.Find(filter).SortBy(d=>d.DataCriacao).Limit(100);
            return await query.ToListAsync();
        }




        //public async Task<List<EntidadeTeste>> Obter(FilterDefinition<EntidadeTeste> filter)
        //{
        //    Console.Clear();
        //    var query = _collection/*.Find(filter)*/.Find(filter)

        //                                        //.SortBy(d => d.Nome)
        //        .Limit(100);

        //    Console.WriteLine("**************");
        //    Console.ForegroundColor = ConsoleColor.Red;
        //    Console.WriteLine(query.());
        //    Console.WriteLine(query.ToString());

        //    Console.ResetColor();
        //    return await query
        //        .ToListAsync();
        //    return null;
        //}

        public async Task Inserir(EntidadeTeste usuario)
        {
            await _collection.InsertOneAsync(usuario);
        }

        public async Task InserirMany(IEnumerable<EntidadeTeste> usuarios)
        {
            await _collection.InsertManyAsync(usuarios);
        }

        public async Task Limpar()
        {
            await _collection.DeleteManyAsync(d => true);
        }

        public async Task CriarIndices()
        {


            var collection = _collection.Database.GetCollection<EntidadeTeste>("EntidadeTeste");

            await collection.Indexes.DropAllAsync();

            var indices = new List<CreateIndexModel<EntidadeTeste>>
            {
                //new CreateIndexModel<EntidadeTeste>(
                //    Builders<EntidadeTeste>.IndexKeys.Ascending(u => u.Nome)
                //),
                // new CreateIndexModel<EntidadeTeste>(
                //    Builders<EntidadeTeste>.IndexKeys.Ascending(u => u.UnidadeId)
                //),
                //  new CreateIndexModel<EntidadeTeste>(
                //    Builders<EntidadeTeste>.IndexKeys.Ascending(u => u.ControleId)
                //),
                //   new CreateIndexModel<EntidadeTeste>(
                //    Builders<EntidadeTeste>.IndexKeys.Ascending(u => u.Cidade)
                //),
                //   new CreateIndexModel<EntidadeTeste>(
                //    Builders<EntidadeTeste>.IndexKeys.Ascending(u => u.Ativo)
                //),
                //new CreateIndexModel<EntidadeTeste>(
                //    Builders<EntidadeTeste>.IndexKeys
                //    .Ascending(u => u.UnidadeId)
                //    .Ascending(u => u.Ativo)
                //    .Ascending(u => u.DataCriacao)                
                //    .Ascending(u => u.ControleId)
                //    .Ascending(u => u.Cidade)
                //),
                //new CreateIndexModel<EntidadeTeste>(
                //    Builders<EntidadeTeste>.IndexKeys
                //    .Ascending(nameof(EntidadeTeste.Indices)+".k")
                //    .Ascending(nameof(EntidadeTeste.Indices)+".v")
                //),
                new CreateIndexModel<EntidadeTeste>(
                    Builders<EntidadeTeste>.IndexKeys.Ascending(x => x.IndicesFiltro)
                ),
                // new CreateIndexModel<EntidadeTeste>(
                //   Builders<EntidadeTeste>.IndexKeys.Text(x => x.IndicesFiltroText)
                //), 
                
                //new CreateIndexModel<EntidadeTeste>(
                //   Builders<EntidadeTeste>.IndexKeys.Ascending(x => "IndicesCompostos.UnidadeId").Ascending(x => "IndicesCompostos.Ativo")
                //),

              new CreateIndexModel<EntidadeTeste>(
                Builders<EntidadeTeste>.IndexKeys                 
                    .Ascending(x => x.Ativo)
                    .Ascending(x => x.UnidadeId),
                new CreateIndexOptions { Name = "tenant_ativo_unidade" }
            ),

            // índice para responsavel
            new CreateIndexModel<EntidadeTeste>(
                Builders<EntidadeTeste>.IndexKeys
                   
                    .Ascending(x => x.Ativo)
                    .Ascending(x => x.Normas),
                new CreateIndexOptions { Name = "tenant_ativo_responsavel" }
            )

//await filterIndexColl.Indexes.CreateManyAsync(new[] { idx1, idx2 });


            };

            await collection.Indexes.CreateManyAsync(indices);
        }
    }
}
