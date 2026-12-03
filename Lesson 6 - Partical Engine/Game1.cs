using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System.Collections.Generic;

namespace Lesson_6___Partical_Engine //Maxym F.
{

    

    public class Game1 : Game 
    {
        private GraphicsDeviceManager _graphics;
        private SpriteBatch _spriteBatch;

        MouseState mouseState;
        KeyboardState keyboardState;
        KeyboardState prevKeyboardState;
        ParticleEngine particleEngine;
        List<Texture2D> particles;
        MouseState prevMouseState;


        public Game1()
        {
            _graphics = new GraphicsDeviceManager(this);
            Content.RootDirectory = "Content";
            IsMouseVisible = true;
        }

        protected override void Initialize()
        {
            // TODO: Add your initialization logic here



            particles = new List<Texture2D>();
            
            base.Initialize();
            
            particleEngine = new ParticleEngine(particles, Vector2.Zero, false);
            
            particleEngine.Enabled = false;

            particleEngine.Color = Color.White;

            particleEngine.Size = 4;
            particleEngine.MaxSize = 8;

        }

        protected override void LoadContent()
        {
            _spriteBatch = new SpriteBatch(GraphicsDevice);

            // TODO: use this.Content to load your game content here

            particles.Add(Content.Load<Texture2D>("Images/circle"));
            particles.Add(Content.Load<Texture2D>("Images/diamond"));
            particles.Add(Content.Load<Texture2D>("Images/star"));


        }

        protected override void Update(GameTime gameTime)
        {
            if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
                Exit();

            // TODO: Add your update logic here


            prevMouseState = mouseState;

            mouseState = Mouse.GetState();

            prevKeyboardState = keyboardState;

            keyboardState = Keyboard.GetState();

            particleEngine.EmitterLocation = mouseState.Position.ToVector2();

            if (mouseState.LeftButton == ButtonState.Pressed) 
            {
                particleEngine.Enabled = true;
            }

            else 
                particleEngine.Enabled = false;

            
            //Colours:
           
            
            if (keyboardState.IsKeyDown(Keys.D1) && prevKeyboardState != keyboardState) 
            {
                particleEngine.Color = Color.Red;
                
            }

            else if (keyboardState.IsKeyDown(Keys.D2) && prevKeyboardState != keyboardState)
            {
                particleEngine.Color = Color.Magenta;
            }

            else if (keyboardState.IsKeyDown(Keys.D3) && prevKeyboardState != keyboardState)
            {
                particleEngine.Color = Color.Blue;
            }

            else if (keyboardState.IsKeyDown(Keys.D4) && prevKeyboardState != keyboardState)
            {
                particleEngine.Color = Color.Yellow;
            }

            if (keyboardState.IsKeyDown(Keys.D5) && prevKeyboardState != keyboardState && !particleEngine.RandomColor)
            {
                particleEngine.RandomColor = true;
            }

            else if (keyboardState.IsKeyDown(Keys.D6) && prevKeyboardState != keyboardState)
            {
                particleEngine.Color = Color.White;
            }

            else if (keyboardState.IsKeyDown(Keys.D5) && prevKeyboardState != keyboardState && particleEngine.RandomColor)
            {
                particleEngine.RandomColor = false;
            }

            //Size

            int scroll = mouseState.ScrollWheelValue - prevMouseState.ScrollWheelValue;


            if (scroll > 0 && keyboardState.IsKeyDown(Keys.N) && particleEngine.Size < particleEngine.MaxSize)
            {
                particleEngine.Size += 1;
                
            }

            else if (scroll < 0 && particleEngine.Size >= 2 && keyboardState.IsKeyDown(Keys.N) && particleEngine.Size > 0)
            {
                particleEngine.Size -= 1;
                
            }

            if (scroll > 0 && keyboardState.IsKeyDown(Keys.M))
            {
                particleEngine.MaxSize += 1;
            }

            else if (scroll < 0 && keyboardState.IsKeyDown(Keys.M) && particleEngine.Size < particleEngine.MaxSize) 
            {
                particleEngine.MaxSize -= 1;
            }

            if (keyboardState.IsKeyDown(Keys.G) && prevKeyboardState != keyboardState && !particleEngine.Gravity)
            {
                particleEngine.Gravity = true;

            }

            else if (keyboardState.IsKeyDown(Keys.G) && prevKeyboardState != keyboardState && particleEngine.Gravity)
            {
                particleEngine.Gravity = false;
            }

                particleEngine.Update();
            
            
            base.Update(gameTime);
        }

        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.Black);

            // TODO: Add your drawing code here

            _spriteBatch.Begin();
            
            
            particleEngine.Draw(_spriteBatch);
            
            
            _spriteBatch.End();

            base.Draw(gameTime);
        }
    }
}
