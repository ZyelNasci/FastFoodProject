using Godot;

// O que a etiqueta de uma barraca mostra: uma imagem e um texto, ou a marca de que ela tem ou não o item.
// O IconScale é o tamanho da imagem dentro da etiqueta, que já é desenhada em dobro
public record StoreNote(Texture2D Icon, string Text = "", bool? HasItem = null, float IconScale = 1f);
