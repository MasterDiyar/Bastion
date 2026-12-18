shader_type canvas_item;

uniform float midpoint = 0.5f;
uniform float amplitude = 0.1f;
unifrom float heattocenter = 1f;

void fragment() {
	if (COLOR != vec4(0,0,0,0)){
		COLOR *= midpoint + amplitude * sin(TIME);
	}
}

//void light() {
//	// Called for every pixel for every light affecting the CanvasItem.
//	// Uncomment to replace the default light processing function with this one.
//}
