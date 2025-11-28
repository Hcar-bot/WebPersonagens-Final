using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Reflection.Metadata;
using WebPersonagens.Data;
using WebPersonagens.Models;

namespace WebPersonagens.Controllers
{
    public class GDadosController : Controller
    {
        private readonly ApplicationDbContext context;
        public GDadosController(ApplicationDbContext contexto)
        {
            this.context = contexto;
        }

        public IActionResult dropAll()
        {
            context.Database.ExecuteSqlRaw("delete from Profissoes");
            context.Database.ExecuteSqlRaw("DBCC CHECKIDENT ('Profissoes', RESEED, 0)");

            context.Database.ExecuteSqlRaw("delete from Universos");
            context.Database.ExecuteSqlRaw("DBCC CHECKIDENT ('Universos', RESEED, 0)");

            context.Database.ExecuteSqlRaw("delete from Personagens");
            context.Database.ExecuteSqlRaw("DBCC CHECKIDENT ('Personagens', RESEED, 0)");

            context.Database.ExecuteSqlRaw("delete from Itens");
            context.Database.ExecuteSqlRaw("DBCC CHECKIDENT ('Itens', RESEED, 0)");

            return View();
        }

        public IActionResult Profissoes()
        {
            context.Database.ExecuteSqlRaw("delete from Profissoes");
            context.Database.ExecuteSqlRaw("DBCC CHECKIDENT ('Profissoes', RESEED, 0)");

            string[] vNome = 
            {
                "Guerreiro", "Mago", "Médico", "Policial", "Cozinheiro", 
                "Engenheiro", "Professor", "Cientista", "Explorador", "Músico"
            };
            string[] vDesc =
            {
                "Protagonista especializado em combate", 
                "Aquele com conhecimento em diversas magias e feitiços",
                "Responsável por curar e cuidar dos outros",
                "Mantém a ordem e protege a sociedade de inflições de lei",
                "Especialista em preparar alimentos deliciosos para os outros",
                "Projeta e constrói estruturas, máquinas e sistemas",
                "Transmite conhecimento e educa os outros para o futuro",
                "Realiza pesquisas e experimentos para expandir o conhecimento",
                "Aventureiro que busca novas terras e descobertas para o seu catálogo",
                "Artista que cria e executa composições musicais para entreter os outros"
            };

            for (int i = 0; i < vNome.Length; i++)
            {
                Profissao pf = new Models.Profissao
                {
                    Nome = vNome[i],
                    Descricao = vDesc[i]
                };
                context.Profissoes.Add(pf);
            }

            context.SaveChanges();

            return View(context.Profissoes.ToList());
        }

        public IActionResult Universos()
        {
            context.Database.ExecuteSqlRaw("delete from Universos");
            context.Database.ExecuteSqlRaw("DBCC CHECKIDENT ('Universos', RESEED, 0)");
            string[] vNome =
            {
                "Kingdom Hearts", "Minecraft", "Genshin Impact", "Star Wars", "Pokémon",
                "Honkai Impact 3rd", "Avatar", "The Legend of Zelda", "Marvel", "DC Comics"
            };
            string[] vDesc =
            {
                "Um mundo fantástico cheio de aventuras, traições e amizades em jogo",
                "Um mundo quadriculado onde a escolha do que você pode fazer fica sob sua escolha",
                "Um mundo desconhecido com muitas aventuras e lugares para explorarem",
                "Uma galáxia distante com batalhas épicas entre o bem e o mal",
                "Um mundo onde criaturas chamadas Pokémon vivem em harmonia com os humanos",
                "Um mundo pós-apocaliptico onde humanos lutam constantemente contra um vírus alienigena",
                "Um mundo onde pessoas podem controlar os elementos da natureza",
                "Um reino cheio de aventuras e desafios para heróis corajosos",
                "Um universo repleto de super-heróis com poderes extraordinários",
                "Um mundo onde heróis e vilões lutam pelo controle do destino"
            };
            for (int i = 0; i < vNome.Length; i++)
            {
                Universo uv = new Models.Universo
                {
                    Nome = vNome[i],
                    Descricao = vDesc[i]
                };
                context.Universos.Add(uv);
            }
            context.SaveChanges();
            return View(context.Universos.ToList());
        }

        public IActionResult Personagens()
        {
            context.Database.ExecuteSqlRaw("delete from Personagens");
            context.Database.ExecuteSqlRaw("DBCC CHECKIDENT ('Personagens', RESEED, 0)");

            string[] pNome = { "Kiana Kaslana", "Kratos", "Castorice", "Lara Croft", "Akito Shinonome",
                              "Atreus", "Mario", "Link", "Chloe Frazer", "Aloy", 
                              "Sora", "Bayonetta", "Mono", "Nathan Drake", "Rosalina" };
            string[] pDesc = {
                "Protagonista feminina de Honkai Impact 3rd, conhecida por sua força e determinação.",
                "Deus da guerra espartano, famoso por sua força brutal e sede de vingança.",
                "Deusa da Morte, conhecida pela sua bondade e maldição de matar tudo que toca com as mãos.",
                "Arqueóloga e aventureira icônica, conhecida por suas habilidades de combate e exploração.",
                "Um cantor e dançarino de música de rua com determinação de ser o melhor.",
                "Filho de Kratos, conhecido por sua coragem e habilidades de arco e flecha.",
                "O encanador mais famoso do mundo dos videogames, conhecido por suas aventuras no Reino dos Cogumelos.",
                "Herói lendário de Hyrule, conhecido por sua coragem e habilidades com a espada.",
                "Caçadora de tesouros habilidosa e astuta, conhecida por suas aventuras ao redor do mundo.",
                "Protagonista de Horizon Zero Dawn, conhecida por sua habilidade em caçar máquinas gigantes.",
                "Protagonista da série Kingdom Hearts, conhecido por sua coragem e amizade.",
                "Bruxa poderosa com habilidades mágicas impressionantes e estilo único.",
                "Um garoto perdido em um mundo distópico onde os adultos não esboçam nenhuma reação.",
                "Caçador de tesouros carismático e aventureiro, conhecido por suas escapadas emocionantes.",
                "Personagem do universo Mario, conhecida por sua graça e poderes cósmicos." };
            
            for (int i = 0; i < pNome.Length; i++)
            {
                Personagem pg = new Models.Personagem
                {
                    Nome = pNome[i],
                    Descricao = pDesc[i],
                    Nivel = new Random().Next(50, 100),
                    VidaMaxima = new Random().Next(90, 2000),
                    ProfissaoId = new Random().Next(1, 10),
                    UniversoId = new Random().Next(1, 10)
                };
                context.Personagens.Add(pg);
            }
            context.SaveChanges();
            return View(context.Personagens.ToList());
        }

        public IActionResult Itens()
        {
            context.Database.ExecuteSqlRaw("delete from Itens");
            context.Database.ExecuteSqlRaw("DBCC CHECKIDENT ('Itens', RESEED, 0)");
            string[] iNome = { "Espada Lendária", "Varinha Mágica", "Armadura de Dragão", "Escudo Sagrado", "Elmo do Destino",
                               "Botas Velozes", "Anel da Invisibilidade", "Capa da Proteção", "Amuleto da Sabedoria", "Bracelete do Poder",
                               "Arma Quântica", "Keyblade", "Lâminas do Caos", "Foice do Vazio", "Espadão"};
            string[] iDesc = {
                "Uma espada poderosa forjada por mestres ferreiros, capaz de derrotar qualquer inimigo.",
                "Uma varinha encantada que canaliza magia para lançar feitiços poderosos.",
                "Uma armadura resistente feita com escamas de dragão, oferecendo proteção superior.",
                "Um escudo sagrado que pode bloquear ataques mágicos e físicos.",
                "Um elmo místico que concede visão aprimorada e proteção contra ataques mentais.",
                "Botas leves que aumentam a velocidade e agilidade do usuário.",
                "Um anel mágico que torna o usuário invisível aos olhos dos inimigos.",
                "Uma capa encantada que oferece proteção contra ataques físicos e mágicos.",
                "Um amuleto que aumenta a sabedoria e o conhecimento do usuário.",
                "Um bracelete poderoso que aumenta a força física e resistência do usuário.",
                "Pistolas criadas com base em energia elemental quântica",
                "Uma espada em formato de chave gigante para abrir portas elementais e lutar contra a escuridão",
                "Um par de lâminas gregas controladas pela raiva e fogo",
                "Uma foice que consegue controlar habilidades do vazio e distorcer a realidade",
                "Uma grande espada usada por pessoas com grande força ajudando em dar um grande dano aos inimigos"};
            for (int i = 0; i < iNome.Length; i++)
            {
                Item it = new Models.Item
                {
                    Nome = iNome[i],
                    Descricao = iDesc[i],
                    Valor = new Random().Next(100, 5000),
                    PersonagemId = new Random().Next(1, 15)
                };
                context.Itens.Add(it);
            }
            context.SaveChanges();
            return View(context.Itens.ToList());
        }
    }
}
