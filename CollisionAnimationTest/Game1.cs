using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;
using System.Collections.Generic;

namespace CollisionAnimationTest
{
    public class Game1 : Game
    {
        private GraphicsDeviceManager _graphics;
        private SpriteBatch _spriteBatch;

        private List<Star> _starList;
        private List<Explosion> _explosionList;

        private Texture2D _hitBox;

        private Random _rng;

        public Game1()
        {
            _graphics = new GraphicsDeviceManager(this);
            Content.RootDirectory = "Content";
            IsMouseVisible = true;
        }

        protected override void Initialize()
        {
            // TODO: Add your initialization logic here

            base.Initialize();


            _hitBox = new Texture2D(GraphicsDevice, 1, 1);
            _hitBox.SetData(new Color[] { Color.White });
        }

        protected override void LoadContent()
        {
            _spriteBatch = new SpriteBatch(GraphicsDevice);

            _starList = new List<Star>();
            _rng = new Random();

            _starList.Add(new Star(_rng.Next(50, 750),-150, Content.Load<Texture2D>("star")));

            _explosionList = new List<Explosion>();
            // TODO: use this.Content to load your game content here
        }

        protected override void Update(GameTime gameTime)
        {
            if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
                Exit();

            // TODO: Add your update logic here
            foreach (Star star in _starList)
            {
                star.Update();
            }


            //Click - check for a star collsion
            for (int i = _starList.Count - 1; i >= 0; i--)
            {
                if (Mouse.GetState().LeftButton == ButtonState.Pressed)
                {
                    if (_starList[i].getBounds().Contains(Mouse.GetState().Position))
                    {
                        _explosionList.Add(new Explosion(_starList[i].getPosition() + new Vector2(-32, -32), Content.Load<Texture2D>("explosionSpriteSheet")));
                        _starList.RemoveAt(i);
                        _starList.Add(new Star(_rng.Next(50, 750), -150, Content.Load<Texture2D>("star")));
                    }
                }
            }


            for (int i = _starList.Count - 1; i >= 0; i--)
            {
                if (_starList[i].getPosition().Y > 580)
                {
                    _starList.RemoveAt(i);
                    _starList.Add(new Star(_rng.Next(50, 750), -150, Content.Load<Texture2D>("star")));
                }
            }

            for (int i = _explosionList.Count - 1; i >= 0; i--)
            {
                if (_explosionList[i].isDoneExploding())
                {
                    _explosionList.RemoveAt(i);
                }
            }


            base.Update(gameTime);
        }

        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.CornflowerBlue);

            // TODO: Add your drawing code here
            foreach (Star star in _starList)
            {
                _spriteBatch.Begin();
                _spriteBatch.Draw(_hitBox, star.getBounds(), Color.Yellow);
                _spriteBatch.End();
            }

            foreach (Star star in _starList)
            {
                star.Draw(_spriteBatch);
            }

            foreach(Explosion exp in _explosionList)
            {
                exp.Draw(_spriteBatch);
            }


            base.Draw(gameTime);
        }
    }
}
