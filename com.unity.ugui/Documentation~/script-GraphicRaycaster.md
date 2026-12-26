# Graphic Raycaster

The Graphic Raycaster is used to raycast against a Canvas. The Raycaster looks at all Graphics on the canvas and determines if any of them have been hit.

You can configure the Graphic Raycaster to ignore backfacing Graphics and to be blocked by 2D or 3D objects in front of it.

## Properties

|**_Property:_** |**_Function:_** |
|:---|:---|
|__Ignore Reversed Graphics__ | Should graphics facing away from the raycaster be considered? |
|__Blocking Objects__ | Type of objects that are checked to determine if they block graphic raycasts. |
|__Blocking Mask__ | The layers of the 2D or 3D objects set in **Blocking Objects** that can block graphic raycasts. This mask doesn't apply to UI Graphics, so a Graphic on a layer that isn't in the mask still receives raycasts. This property has no effect when the Canvas **Render Mode** is **Screen Space - Overlay**, or when **Blocking Objects** is **None**. |
