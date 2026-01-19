<template>
  <div class="bg-white p-6 rounded-lg shadow-inner max-h-[80vh] overflow-y-auto w-full max-w-6xl mx-auto">
    <div class="grid grid-cols-5 gap-3">
      <DaySlot
        v-for="day in weekDates"
        :key="day.toISOString()"
        :date="day"
        :minDate="minDate"
        :maxDate="maxDate"
        :schedule="getScheduleForDate(day)"
        :duration="appointmentDuration"
        @select="$emit('slotSelected', $event)"
      />
    </div>
  </div>
</template>

<script setup lang="ts">
import DaySlot from '@/components/DaySlot.vue'

const props = defineProps<{
  weekDates: Date[]
  appointmentDuration: number
  getScheduleForDate: (date: Date) => any[]
  minDate: Date
  maxDate: Date
}>()
</script>
