<template>
  <div>
    <canvas ref="canvas"></canvas>
    <AppDialog v-model="dialogPersonagem">
      <NovoPersonagem></NovoPersonagem>
    </AppDialog>
  </div>
</template>

<script>
import AppDialog from "./components/AppDialog.vue";
import NovoPersonagem from "./components/Personagem/NovoPersonagem.vue";

export default {
  name: "App",
  components: {
    AppDialog,
    NovoPersonagem,
  },
  data() {
    return {
      canvas: null,
      canvasContext: null,
      dialogPersonagem:true,
    };
  },
  mounted() {
    this.canvas = this.$refs.canvas;
    this.canvasContext = this.canvas.getContext("2d");
    console.log(this.canvasContext);
  },
  methods: {
    desenharMenu(){

    }
  }
};
</script>

<style lang="scss">
@use "./assets//theme.scss";

#app {
  font-family: Avenir, Helvetica, Arial, sans-serif;
  -webkit-font-smoothing: antialiased;
  -moz-osx-font-smoothing: grayscale;
  text-align: center;
  color: #2c3e50;
  margin-top: 60px;
}
canvas {
  width: 100%;
  height: 100%;
}
</style>
