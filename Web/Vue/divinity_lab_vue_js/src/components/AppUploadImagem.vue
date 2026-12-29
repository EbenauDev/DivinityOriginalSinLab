<template>
  <label>
    <input ref="uploadImagem" type="file" hidden @change="manipularArquivo" />
  </label>
</template>
<script>
export default {
  name: "AppUploadImagem",
  props: {
    imagemCallback: {
      type: Function,
    },
  },
  data() {
    return { imagemFile: null };
  },
  methods: {
    manipularArquivo(event) {
      console.log(event);
    },
  },
};
</script>
