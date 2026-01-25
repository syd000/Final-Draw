shader_type canvas_item;

uniform sampler2D screen_texture : hint_screen_texture, repeat_disable, filter_linear_mipmap;

// Position of the glow line (0 = top, 1 = bottom)
// For a table covering bottom half, try ~0.5–0.6
uniform float glow_y : hint_range(0, 1) = 0.55;

// How tall the glow is (smaller = tighter)
uniform float glow_height : hint_range(0, 0.2) = 0.05;

// Blur strength (higher = stronger glow)
uniform float blur_amount : hint_range(0, 6) = 3.5;

// Glow color
uniform vec3 glow_color : source_color = vec3(1.0, 0.15, 0.15);

// Intensity of the glow
uniform float glow_strength : hint_range(0, 5) = 2.5;

void fragment() {
    vec4 original = texture(screen_texture, SCREEN_UV);
    vec4 blurred  = textureLod(screen_texture, SCREEN_UV, blur_amount);

    // Distance above the table edge
    float dist = UV.y - glow_y;

    // Only affect pixels ABOVE the table
    float mask = smoothstep(0.0, glow_height, dist);
    mask = 1.0 - mask;

    // Kill anything below the line
    mask *= step(glow_y, UV.y);

    // Strong glow falloff
    float glow = pow(mask, 3.0);

    // Additive red glow from blurred image
    vec3 glow_rgb = blurred.rgb * glow_color * glow_strength;

    vec3 final_rgb = original.rgb + glow_rgb * glow;

    COLOR = vec4(final_rgb, original.a);
}
