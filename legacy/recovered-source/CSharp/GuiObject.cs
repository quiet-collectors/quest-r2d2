using UnityEngine;

[ExecuteInEditMode]
public class GuiObject : MonoBehaviour
{
	public enum HorizontalPosition
	{
		Left,
		Center,
		Right
	}

	public enum VerticalPosition
	{
		Top,
		Middle,
		Bottom
	}

	public enum ProportionalPos
	{
		Disabled,
		Horizontal,
		Vertical,
		Horizontal_Mantaining_Aspect_Ratio,
		Vertical_Mantaining_Aspect_Ratio,
		Both
	}

	public enum ProportionalSca
	{
		Disabled,
		Horizontal,
		Vertical,
		Horizontal_Mantaining_Aspect_Ratio,
		Vertical_Mantaining_Aspect_Ratio,
		Both,
		StretchHorizontal,
		StretchVertical,
		StretchBoth
	}

	public HorizontalPosition HorizontalPositioning;

	public VerticalPosition VerticalPositioning;

	[HideInInspector]
	public bool ProportionalPositioning;

	[HideInInspector]
	public bool ProportionalScaling;

	public ProportionalPos ProportionalPosition;

	public ProportionalSca ProportionalScale;

	public Vector2 pivot = pivot;

	public int x;

	public int y;

	public int width;

	public int height;

	public float rotation;

	public int depth;

	public Color color;

	public bool MouseEnabled;

	public bool guide;

	public bool visible;

	[HideInInspector]
	public Rect finalRect;

	[HideInInspector]
	public Color finalColor;

	[HideInInspector]
	public float finalRotation;

	[HideInInspector]
	public float finalDepth;

	[HideInInspector]
	public Vector2 finalPivot;

	private Transform parentTransform;

	private GuiObjectContainer parent;

	protected Matrix4x4 guiMatrix;

	public GuiObjectContainer Parent => parent;

	public event MouseEventHandler MouseEvent;

	public GuiObject()
	{
		ref Color reference = ref color;
		reference = new Color(1f, 1f, 1f, 1f);
		color = color;
		visible = true;
		ref Rect reference2 = ref finalRect;
		reference2 = new Rect(0f, 0f, 0f, 0f);
		finalRect = finalRect;
		finalColor = Color.white;
		finalPivot = default(Vector2);
		finalPivot = finalPivot;
		base._002Ector();
	}

	protected virtual void Start()
	{
		OnEnable();
	}

	public void GuiPreDraw()
	{
		guiMatrix = GUI.matrix;
		finalRect.width = width;
		finalRect.height = height;
		finalRect.x = x;
		finalRect.y = y;
		if (ProportionalScale == ProportionalSca.Horizontal || ProportionalScale == ProportionalSca.Both)
		{
			finalRect.width *= GuiParameters.scaleFactorX;
		}
		if (ProportionalScale == ProportionalSca.Vertical || ProportionalScale == ProportionalSca.Both)
		{
			finalRect.height *= GuiParameters.scaleFactorY;
		}
		if (ProportionalScale == ProportionalSca.Horizontal_Mantaining_Aspect_Ratio)
		{
			finalRect.width *= GuiParameters.scaleFactorX;
			finalRect.height *= GuiParameters.scaleFactorX;
		}
		if (ProportionalScale == ProportionalSca.Vertical_Mantaining_Aspect_Ratio)
		{
			finalRect.width *= GuiParameters.scaleFactorY;
			finalRect.height *= GuiParameters.scaleFactorY;
		}
		if (ProportionalPosition == ProportionalPos.Horizontal || ProportionalPosition == ProportionalPos.Both)
		{
			finalRect.x *= GuiParameters.scaleFactorX;
		}
		if (ProportionalPosition == ProportionalPos.Vertical || ProportionalPosition == ProportionalPos.Both)
		{
			finalRect.y *= GuiParameters.scaleFactorY;
		}
		if (ProportionalPosition == ProportionalPos.Horizontal_Mantaining_Aspect_Ratio)
		{
			finalRect.x *= GuiParameters.scaleFactorX;
			finalRect.y *= GuiParameters.scaleFactorX;
		}
		if (ProportionalPosition == ProportionalPos.Vertical_Mantaining_Aspect_Ratio)
		{
			finalRect.x *= GuiParameters.scaleFactorY;
			finalRect.y *= GuiParameters.scaleFactorY;
		}
		if (ProportionalScale == ProportionalSca.StretchHorizontal || ProportionalScale == ProportionalSca.StretchBoth)
		{
			finalRect.width += parent.finalRect.width;
		}
		if (ProportionalScale == ProportionalSca.StretchVertical || ProportionalScale == ProportionalSca.StretchBoth)
		{
			finalRect.height += parent.finalRect.height;
		}
		if (parentTransform != base.transform.parent)
		{
			parent.UnregisterObject(this);
			parentTransform = base.transform.parent;
			parent = (GuiObjectContainer)base.transform.parent.GetComponent(typeof(GuiObjectContainer));
			if ((bool)parent)
			{
				parent.RegisterObject(this);
			}
			OnParentChange();
		}
		if ((bool)parent && (bool)parentTransform)
		{
			if (finalDepth != (float)depth)
			{
				finalDepth = depth;
			}
			finalRotation = parent.finalRotation + rotation;
			finalRect.x += parent.finalRect.x;
			finalRect.y += parent.finalRect.y;
			finalColor = parent.finalColor * color;
			finalPivot = parent.finalPivot + finalPivot;
			switch (HorizontalPositioning)
			{
			case HorizontalPosition.Center:
				finalRect.x = parent.finalRect.width / 2f - finalRect.width / 2f + finalRect.x;
				break;
			case HorizontalPosition.Right:
				finalRect.x = parent.finalRect.width - finalRect.width + finalRect.x;
				break;
			}
			switch (VerticalPositioning)
			{
			case VerticalPosition.Middle:
				finalRect.y = parent.finalRect.height / 2f - finalRect.height / 2f + finalRect.y;
				break;
			case VerticalPosition.Bottom:
				finalRect.y = parent.finalRect.height - finalRect.height + finalRect.y;
				break;
			}
		}
		else
		{
			finalColor = color;
			switch (HorizontalPositioning)
			{
			case HorizontalPosition.Center:
				finalRect.x = (float)(Screen.width / 2) - finalRect.width / 2f + finalRect.x;
				break;
			case HorizontalPosition.Right:
				finalRect.x = (float)Screen.width - finalRect.width + finalRect.x;
				break;
			}
			switch (VerticalPositioning)
			{
			case VerticalPosition.Middle:
				finalRect.y = (float)(Screen.height / 2) - finalRect.height / 2f + finalRect.y;
				break;
			case VerticalPosition.Bottom:
				finalRect.y = (float)Screen.height - finalRect.height + finalRect.y;
				break;
			}
		}
		finalPivot.x = finalRect.x + pivot.x;
		finalPivot.y = finalRect.y + pivot.y;
	}

	public void GuiPostDraw()
	{
		if (!Mathf.Approximately(rotation, 0f))
		{
			GUI.matrix = guiMatrix;
		}
	}

	public virtual void GuiDraw()
	{
		if (!Mathf.Approximately(rotation, 0f))
		{
			GUIUtility.RotateAroundPivot(rotation, finalPivot);
		}
		if (guide)
		{
			GUI.color = Color.white;
			GUI.Box(finalRect, "");
		}
		GUI.color = finalColor;
	}

	private void MouseOver()
	{
		GuiParameters.mouseTriggered = true;
		GuiParameters.previousMouseInteraction = MouseInteraction.MouseOver;
		GuiParameters.previousMouseObject = this;
		if (this.MouseEvent != null)
		{
			this.MouseEvent(this, new MouseEventArgs(MouseInteraction.MouseOver));
		}
		OnMouseOver();
	}

	private void MouseOut()
	{
		GuiParameters.previousMouseInteraction = MouseInteraction.MouseOut;
		if (this.MouseEvent != null)
		{
			this.MouseEvent(this, new MouseEventArgs(MouseInteraction.MouseOut));
		}
		OnMouseOut();
	}

	private void MouseUp()
	{
		GuiParameters.mouseTriggered = true;
		GuiParameters.previousMouseInteraction = MouseInteraction.MouseUp;
		GuiParameters.previousMouseObject = this;
		if (this.MouseEvent != null)
		{
			this.MouseEvent(this, new MouseEventArgs(MouseInteraction.MouseUp));
		}
		OnMouseUp();
	}

	private void MouseDown()
	{
		GuiParameters.mouseTriggered = true;
		GuiParameters.previousMouseInteraction = MouseInteraction.MouseDown;
		GuiParameters.previousMouseObject = this;
		if (this.MouseEvent != null)
		{
			this.MouseEvent(this, new MouseEventArgs(MouseInteraction.MouseDown));
		}
		OnMouseDown();
	}

	private void MouseDragOver()
	{
		GuiParameters.mouseTriggered = true;
		GuiParameters.previousMouseInteraction = MouseInteraction.DragOver;
		GuiParameters.previousMouseObject = this;
		if (this.MouseEvent != null)
		{
			this.MouseEvent(this, new MouseEventArgs(MouseInteraction.DragOver));
		}
		OnMouseDragOut();
	}

	private void MouseDragOut()
	{
		GuiParameters.previousMouseInteraction = MouseInteraction.DragOut;
		if (this.MouseEvent != null)
		{
			this.MouseEvent(this, new MouseEventArgs(MouseInteraction.DragOut));
		}
		OnMouseDragOut();
	}

	public virtual void OnMouseOver()
	{
	}

	public virtual void OnMouseOut()
	{
	}

	public virtual void OnMouseUp()
	{
	}

	public virtual void OnMouseDown()
	{
	}

	public virtual void OnMouseDragOver()
	{
	}

	public virtual void OnMouseDragOut()
	{
	}

	public virtual void OnParentChange()
	{
	}

	public virtual void OnEnable()
	{
		if (!GuiParameters.IsInitialized)
		{
			return;
		}
		if (ProportionalPositioning)
		{
			ProportionalPositioning = false;
			ProportionalPosition = ProportionalPos.Both;
		}
		if (ProportionalScaling)
		{
			ProportionalScaling = false;
			ProportionalScale = ProportionalSca.Both;
		}
		if ((bool)base.gameObject.transform.parent)
		{
			parent = (GuiObjectContainer)base.gameObject.transform.parent.GetComponent(typeof(GuiObjectContainer));
			parentTransform = base.gameObject.transform.parent;
			if (parent != null)
			{
				parent.RegisterObject(this);
			}
		}
	}

	public virtual void OnDisable()
	{
		if (GuiParameters.IsInitialized && (bool)parent)
		{
			parent.UnregisterObject(this);
		}
	}

	public virtual void CheckMouseInput()
	{
		if (GuiParameters.mouseTriggered || !MouseEnabled)
		{
			return;
		}
		Matrix4x4 matrix4x = GUI.matrix * GUI.matrix.inverse;
		Vector3 v = new Vector3(Event.current.mousePosition.x, Event.current.mousePosition.y);
		Vector3 point = matrix4x.MultiplyPoint3x4(v);
		if (finalRect.Contains(point))
		{
			if (GuiParameters.previousMouseObject == null)
			{
				if (Input.GetMouseButton(0))
				{
					MouseDragOver();
				}
				else
				{
					MouseOver();
				}
			}
			else if (GuiParameters.previousMouseObject == this)
			{
				switch (GuiParameters.previousMouseInteraction)
				{
				case MouseInteraction.MouseOver:
					if (Input.GetMouseButton(0))
					{
						MouseDown();
					}
					else
					{
						GuiParameters.mouseTriggered = true;
					}
					break;
				case MouseInteraction.MouseDown:
				case MouseInteraction.DragOver:
					if (!Input.GetMouseButton(0))
					{
						MouseUp();
					}
					else
					{
						GuiParameters.mouseTriggered = true;
					}
					break;
				case MouseInteraction.MouseUp:
					if (Input.GetMouseButton(0))
					{
						MouseDown();
					}
					else
					{
						GuiParameters.mouseTriggered = true;
					}
					break;
				case MouseInteraction.MouseOut:
				case MouseInteraction.DragOut:
					break;
				}
			}
			else
			{
				if (!(GuiParameters.previousMouseObject != this) || !(GuiParameters.previousMouseObject != null))
				{
					return;
				}
				if (Input.GetMouseButton(0))
				{
					if (GuiParameters.previousMouseInteraction == MouseInteraction.MouseDown)
					{
						GuiParameters.previousMouseObject.MouseDragOut();
					}
					else
					{
						GuiParameters.previousMouseObject.MouseOut();
					}
					MouseDragOver();
				}
				else
				{
					if (GuiParameters.previousMouseInteraction == MouseInteraction.MouseDown)
					{
						GuiParameters.previousMouseObject.MouseDragOut();
					}
					else
					{
						GuiParameters.previousMouseObject.MouseOut();
					}
					MouseOver();
				}
			}
		}
		else if (GuiParameters.previousMouseObject == this)
		{
			if (Input.GetMouseButton(0))
			{
				MouseDragOut();
				GuiParameters.previousMouseObject = null;
			}
			else if (GuiParameters.previousMouseInteraction == MouseInteraction.MouseOut)
			{
				GuiParameters.previousMouseInteraction = MouseInteraction.Nothing;
				GuiParameters.previousMouseObject = null;
			}
			else
			{
				MouseOut();
				GuiParameters.previousMouseObject = null;
			}
		}
	}
}
