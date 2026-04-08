using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;

namespace CollisionAnimationTest
{
    internal class Star
    {
        private float x, y, _starSpeed;
        private Texture2D _starTexture;
        private Color _starColor;

        public Star(float x, float y, Texture2D starTexture)
        {
            this.x = x;
            this.y = y;
            _starTexture = starTexture;
            _starColor = Color.White;
            _starSpeed = 1.5f;
        }

        public Rectangle getBounds()
        {
            Rectangle bounds = new Rectangle((int)x + 6, (int)y + 10, _starTexture.Width - 12, _starTexture.Height - 20);
            return bounds;
        }

        public void Update()
        {
            y += _starSpeed;
        }

        public Vector2 getPosition()
        {
            return new Vector2(x, y);
        }

        public void Draw(SpriteBatch spriteBatch)
        {
            spriteBatch.Begin();
            spriteBatch.Draw(_starTexture, new Vector2(x,y), _starColor);
            spriteBatch.End();
        }
    }
}
