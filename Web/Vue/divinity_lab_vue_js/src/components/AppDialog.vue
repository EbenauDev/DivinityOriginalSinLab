<template>
  <div class="app-dialog" v-if="modelValue">
    <div class="dialog">
      <slot></slot>
    </div>
  </div>
</template>
<script>
export default {
  name: "AppDialog",
  props: {
    modelValue: {
      type: Boolean,
      default: false,
    },
  },
};
</script>
<style style="scss">
.app-dialog {
    display: flex;
    justify-content: center;
    align-items: center;
    z-index: 999;
    position: absolute;
    top: 0;
    left: 0;
    width: 100%;
    height: 100vh;
    background: #e5e5e5a8;


  .dialog {
    background: #1616165c;
    width: 500px;
    min-height: 400px;
    background-color: #fff;
    border-radius: var(--border-radius);
  }
}
</style>
