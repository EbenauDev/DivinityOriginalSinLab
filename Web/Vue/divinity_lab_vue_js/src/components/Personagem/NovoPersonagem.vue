<template>
    <div>
        <AppUploadImagem></AppUploadImagem>
    </div>
</template>
<script>
import AppUploadImagem from "../AppUploadImagem.vue";

export default {
  name: "NovoPersonagem",
  components: {
    AppUploadImagem,
  },
  data() {
    return {
      personagem: {},
    };
  },
};
</script>
