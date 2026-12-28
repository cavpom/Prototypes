(async function startPrototype() {
  const status = document.querySelector("#app .loading");
  const preloads = [...document.querySelectorAll('link[rel="preload"][as="image"]')];
  let loaded = 0;
  status.textContent = `Loading symbols ${loaded}/${preloads.length}…`;

  try {
    // Keep references through startup so the first board can reuse decoded images.
    const sprites = preloads.map(link => {
      const image = new Image();
      image.src = link.href;
      return image;
    });
    await Promise.allSettled(sprites.map(async image => {
      await image.decode();
      status.textContent = `Loading symbols ${++loaded}/${sprites.length}…`;
    }));
    if (loaded !== sprites.length) {
      throw new Error(`Loaded ${loaded} of ${sprites.length} symbols`);
    }

    status.textContent = "Starting Basswater…";
    await Blazor.start();
  } catch (error) {
    status.textContent = "Could not load Basswater.";
    document.getElementById("blazor-error-ui").style.display = "block";
    console.error(error);
  }
})();
