Shader "Custom/Mask"
{
	Properties{}

	SubShader{

		Tags {
			"RenderType" = "Opaque"
		}

		Pass { ZWrite Off }
			// TODO (workshop) : ce disque ne doit pas cacher l'intérieur du trou.
			// Quel état de rendu faut-il changer ?
		
	}
}
