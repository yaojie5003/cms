<template>
  <section class="graph-panel">
    <div class="graph-badge">
      知识图谱
    </div>
    <svg class="graph-canvas" viewBox="0 0 360 220" role="img" aria-label="知识图谱">
      <line v-for="edge in edges" :key="`${edge.from.label}-${edge.to.label}`" :x1="edge.from.x" :y1="edge.from.y" :x2="edge.to.x" :y2="edge.to.y" stroke="#64748b" stroke-width="1"/>
      <g v-for="node in nodes" :key="node.label">
        <circle :cx="node.x" :cy="node.y" r="26" :fill="node.fill" stroke="#94a3b8" />
        <text :x="node.x" :y="node.y + 4" text-anchor="middle" fill="white" font-size="10">
          {{ node.label }}
        </text>
      </g>
    </svg>
  </section>
</template>

<script setup lang="ts">
const nodes = [
  { label: '入门', x: 180, y: 110, fill: '#1f2937' },
  { label: '文档', x: 105, y: 72, fill: '#164e63' },
  { label: '标签', x: 252, y: 72, fill: '#4c1d95' },
  { label: '媒体', x: 104, y: 155, fill: '#065f46' },
  { label: '发布', x: 255, y: 155, fill: '#7c2d12' },
]

const edges = [
  { from: nodes[0]!, to: nodes[1]! },
  { from: nodes[0]!, to: nodes[2]! },
  { from: nodes[0]!, to: nodes[3]! },
  { from: nodes[0]!, to: nodes[4]! },
]
</script>

<style scoped>
.graph-panel {
  position: relative;
  min-height: 0;
  overflow: hidden;
  background:
    linear-gradient(#222 1px, transparent 1px),
    linear-gradient(90deg, #222 1px, transparent 1px),
    var(--vscode-editor);
  background-size: 22px 22px;
}

.graph-panel::after {
  position: absolute;
  inset: 0;
  pointer-events: none;
  background: radial-gradient(circle at 50% 50%, transparent, rgb(30 30 30 / 0.55));
  content: "";
}

.graph-badge {
  position: absolute;
  left: 10px;
  top: 9px;
  z-index: 1;
  border: 1px solid #6d5acd;
  border-radius: 2px;
  background: #3c2c74;
  padding: 3px 7px;
  color: white;
  font-size: 11px;
  font-weight: 700;
}

.graph-canvas {
  position: relative;
  z-index: 1;
  width: 100%;
  height: 100%;
}
</style>
