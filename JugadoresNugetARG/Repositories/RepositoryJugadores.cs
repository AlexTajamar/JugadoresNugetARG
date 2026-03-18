using JugadoresNugetARG.Models;
using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Linq;

namespace JugadoresNugetARG.Repositories
{
    public class RepositoryJugadores
    {
        private XDocument document;

        public RepositoryJugadores()
        {
            //string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data", "jugadores.xml");
            //document = XDocument.Load(path);

            string resourceName = "JugadoresNugetARG.jugadores.xml";
            Stream stream = this.GetType().Assembly.GetManifestResourceStream(resourceName);
            document = XDocument.Load(stream);
        }

        public List<Jugador> GetJugadores()
        {
            var consulta = from datos in this.document.Descendants("jugador")
                           select datos;
            List<Jugador> players = new List<Jugador>();
            foreach(var tag in consulta)
            {
                Jugador j = new Jugador();
                j.Nombre = tag.Element("nombre").Value;
                j.Numero = int.Parse(tag.Element("numero").Value);
                j.Posicion = tag.Element("posicion").Value;
                j.Edad = int.Parse(tag.Element("edad").Value);
                j.Imagen = tag.Element("imagem").Value;

                players.Add(j);
            }

            return players;
        }
    }
}
