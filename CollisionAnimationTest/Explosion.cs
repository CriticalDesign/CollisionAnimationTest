using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;

namespace CollisionAnimationTest
{
    internal class Explosion
    {
        private Vector2 _position;
        private Texture2D _explostionTexture;
        private int _frameNumber, _animationFrameCount;


        public Explosion(Vector2 position, Texture2D explosion)
        {
            _position = position;
            _explostionTexture = explosion;

            _frameNumber = 0;
            _animationFrameCount = 0;
        }

        public bool isDoneExploding()
        {
            if (_frameNumber >= 8)
                return true;
            else 
                return false;
        }



        public void Draw(SpriteBatch spriteBatch)
        {
            _animationFrameCount++;
            if (_animationFrameCount >= 5)
            {
                _animationFrameCount = 0;
                if (_frameNumber < 8)
                    _frameNumber++;
            }

            spriteBatch.Begin();
            spriteBatch.Draw(
                _explostionTexture,
                _position,                        
                new Rectangle(128 * _frameNumber, 0, 128, 128),      //subsection of the sprite sheet
                Color.White,
                0f,                                 //rotation
                new Vector2(0, 0),                  //origin
                1,                                  //scale
                SpriteEffects.None,
                0                                   //depth
                );
            spriteBatch.End();
        }
    }
}
