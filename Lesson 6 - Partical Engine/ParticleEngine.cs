using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;

using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lesson_6___Partical_Engine
{

    


    public class ParticleEngine
    {

        

        private Random _generator;
        private Vector2 _emitterLocation { get; set; }
        private List<Particle> _particles;
        private List<Texture2D> _textures;
        private bool _enabled;
        private Color _color;
        public int _minSize;
        public int _maxSize;
        public bool _gravity;

        

        private bool _randomColor;
        public bool Enabled
        {
            get { return _enabled; }
            set { _enabled = value; }
        }
        public Vector2 EmitterLocation
        {
            get { return _emitterLocation; }
            set { _emitterLocation = value; }
        }

        public Color Color 
        {
            get { return _color; }
            set { _color = value; }
        }

        public bool RandomColor 
        {
            get { return _randomColor; }
            set { _randomColor = value; }
            
        }

        public bool Gravity 
        {
            get { return _gravity; }
            set { _gravity = value; }
        }

        public int Size 
        {
            get { return _minSize; }
            set { _minSize = value; }
        }

        public int MaxSize 
        {
            get { return _maxSize; }
            set { _maxSize = value; }
        }

        public ParticleEngine(List<Texture2D> textures, Vector2 location, bool enabled)
        {
            _emitterLocation = location;
            _textures = textures;
            _particles = new List<Particle>();
            _generator = new Random();
            _enabled = enabled;
            _color = Color;
            _gravity = false;
        }

       

        private Particle GenerateNewParticle()
        {
            Texture2D texture = _textures[_generator.Next(_textures.Count)];
            
            Vector2 position = _emitterLocation;
            Vector2 velocity = new Vector2(
            1f * (float)(_generator.NextDouble() * 2 - 1),
            1f * (float)(_generator.NextDouble() * 2 - 1));
            
            float angle = 0;
            float angularVelocity = 0.1f * (float)(_generator.NextDouble() * 2 - 1);

            Color color;

            

            if (_randomColor) 
            {
                color = new Color((float)_generator.NextDouble(), (float)_generator.NextDouble(), (float)_generator.NextDouble());
            }

            else 
                color = _color;

            int size = _generator.Next(_minSize, _maxSize);
            
            int ttl = 20 + _generator.Next(40);

            if (_gravity) 
            {
                velocity *= -1;
            }
           
            return new Particle(texture, position, velocity, angle, angularVelocity, color, size, ttl);

           
           
        }

        

        public void Update()
        {
            if (_enabled)
            {
                int total = 10;
                for (int i = 0; i < total; i++)
                {
                    _particles.Add(GenerateNewParticle());
                }
            }
            
            for (int i = 0; i < _particles.Count; i++)
            {
                _particles[i].Update(_gravity);
                if (_particles[i].Dead)
                {
                    _particles.RemoveAt(i);
                    i--;
                }
            }
        }

        public void Draw(SpriteBatch spriteBatch)
        {
            foreach (Particle particle in _particles)
                particle.Draw(spriteBatch);
        }







    }






}
