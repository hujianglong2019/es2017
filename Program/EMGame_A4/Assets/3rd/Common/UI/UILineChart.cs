using System.Collections.Generic;

namespace UnityEngine.UI.Extensions
{
    [AddComponentMenu("UI/Extensions/Primitives/LineChart")]
    public class UILineChart : MaskableGraphic
    {
        public List<Vector2> _points = new List<Vector2>();
        protected List<Vector2> _pointsWithIntersection = new List<Vector2>();
        protected List<Vector2> _vertexs = new List<Vector2>();

        public Color _upColor;
        public Color _downColor;

        public void Refresh()
        {
            _pointsWithIntersection = new List<Vector2>();
            
            for (int i = 0; i < _points.Count - 1; i++)
            {
                _pointsWithIntersection.Add(_points[i]);

                if (_points[i].y*_points[i+1].y < 0)
                {
                    float dis = _points[i + 1].x - _points[i].x; 
                    float factor = Mathf.Abs(_points[i].y) / (Mathf.Abs(_points[i].y) + Mathf.Abs(_points[i + 1].y));
                    float x = _points[i].x + dis * factor;
                    _pointsWithIntersection.Add(new Vector2(x, 0));
                }
            }
            if(_points.Count > 0)
                _pointsWithIntersection.Add(_points[_points.Count-1]);

            _vertexs = new List<Vector2>();
            for(int i=0;i< _pointsWithIntersection.Count-1;i++)
            {
                _vertexs.Add(new Vector2(_pointsWithIntersection[i].x,0));
                _vertexs.Add(_pointsWithIntersection[i]);
                _vertexs.Add(_pointsWithIntersection[i + 1]);
                _vertexs.Add(_pointsWithIntersection[i + 1]);
                _vertexs.Add(new Vector2(_pointsWithIntersection[i+1].x, 0));
                _vertexs.Add(new Vector2(_pointsWithIntersection[i].x, 0));
            }
        }
        protected UIVertex[] SetVbo(Vector2[] vertices, Vector2[] uvs)
        {
            UIVertex[] vbo = new UIVertex[4];
            for (int i = 0; i < vertices.Length; i++)
            {
                var vert = UIVertex.simpleVert;
                vert.color = color;
                vert.position = vertices[i];
                vert.uv0 = uvs[i];
                vbo[i] = vert;
            }
            return vbo;
        }
        protected override void OnPopulateMesh(VertexHelper vh)
        {
            Refresh();
            vh.Clear();
            List<UIVertex> verts = new List<UIVertex>();
            for(int i=0;i < _vertexs.Count;i++)
            {
                UIVertex vert0 = new UIVertex();
                vert0.position = new Vector3(_vertexs[i].x, _vertexs[i].y);

                if (_vertexs[i].y>0)
                    vert0.color = _upColor;
                else if (_vertexs[i].y < 0)
                    vert0.color = _downColor;
                else if (_vertexs[i].y == 0)
                {
                    int triangleIndex = i / 3;
                    if(_vertexs[triangleIndex*3].y>=0 && _vertexs[triangleIndex * 3+1].y>=0 && _vertexs[triangleIndex * 3 + 2].y>=0)
                    {
                        vert0.color = _upColor;
                    }
                    else
                    {
                        vert0.color = _downColor;
                    }    
                }
                   
                vert0.uv0 = Vector2.zero;
                verts.Add(vert0);
            }
            vh.AddUIVertexTriangleStream(verts);
            transform.localScale = new Vector3(1,1,1);
        }
    }
}