shader_type canvas_item;

uniform vec4 color : source_color;

void fragment() {
	
	if (COLOR == vec4(1,1,1,1) )
		COLOR = color;
}

//void light() {
//	// Called for every pixel for every light affecting the CanvasItem.
//	// Uncomment to replace the default light processing function with this one.
//}
