# Interaction HUD

Both hospital scenes own a screen-space overlay called InteractionHUD. It has one inactive PromptContainer with a dark translucent backing, and a warm-white Liberation Sans SDF label reading “Press E to interact”. Container size is 320 × 48 reference pixels, bottom-centered with a 64 px inset. The scaler uses a 1920 × 1080 reference and a 0.5 width/height match. Neither graphic receives raycasts. There is no GraphicRaycaster, additional EventSystem or camera dependency on the canvas.

The spawner binds the scene label to the selected player's existing PlayerInteraction component. Visibility shares the exact target chosen for E. The prompt is hidden after binding, on interaction disable, on camera loss and when the existing target is lost. The optional binding preserves interaction when no label is supplied. Legacy direct labels still use their own GameObject for visibility.
