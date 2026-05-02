shader_type canvas_item;

void fragment() {
	vec4 this_color = texture(TEXTURE, UV);
	vec4 inverse_brighter = vec4(1.0) - (this_color / 3.0);
	COLOR = vec4(inverse_brighter.rgb, this_color.a);
}
 