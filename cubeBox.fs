#version 330 core
out vec4 FragColor;

in vec2 TexCoord;
uniform float mixValue;

//container的采样器
uniform sampler2D texture1;
//png的采样器
uniform sampler2D texture2;

void main()
{
	// FragColor = texture(texture1, TexCoord) * vec4(ourColor,1.0);
        // FragColor = texture(texture1, TexCoord);
        FragColor = mix(texture(texture1, TexCoord), texture(texture2, TexCoord), mixValue);
	// FragColor = mix(texture(texture1, TexCoord), texture(texture2, vec2(1.0-TexCoord.x,TexCoord.y)), 0.2);
}
