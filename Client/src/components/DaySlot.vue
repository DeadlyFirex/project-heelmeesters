<script setup lang="ts">
    import { computed } from 'vue';
    import TimeSlot from '@/components/TimeSlot.vue';
    
    const props = defineProps<{
        date: Date
        minDate: Date
        maxDate: Date
        schedule: { start: Date, end: Date }[]
        duration: number | null
    }>()

    props.date.setHours(0,0,0,0)
    props.minDate.setHours(0,0,0,0)
    props.maxDate.setHours(0,0,0,0)

    const emit = defineEmits<{
    (e: 'select', slot: { start: Date, end: Date, date: Date }): void
    }>()

    const formattedDay = computed(() => {
        return props.date.toLocaleDateString('nl-NL', { weekday: 'long', day: 'numeric' })
    })

    const slots = computed(() => {
        if (!props.duration) return []
        
        const Slots: { start: Date, end: Date, available: boolean }[] = []
        
        const dayStart = new Date(props.date)
        dayStart.setHours(8,0,0,0)
        const dayEnd = new Date(props.date)
        dayEnd.setHours(20,0,0,0)

        let current = new Date(dayStart)
        while (current < dayEnd) {
            const slotStart = new Date(current)
            const slotEnd = new Date(current)
            let slotAvailability = true
            slotEnd.setMinutes(slotEnd.getMinutes() + props.duration)

            if (
                props.date > props.minDate && 
                props.date <= props.maxDate && 
                !props.schedule.some(ev => {
                    const evStart = new Date(ev.start)
                    const evEnd = new Date(ev.end)
                    return slotStart < evEnd && slotEnd > evStart
                })) {
                slotAvailability = false
            }

            Slots.push({ start: slotStart, end: slotEnd, available: slotAvailability })

            current.setMinutes(current.getMinutes() + props.duration)
        }

        return Slots
    })

    function handleSlotSelect(slot: { start: Date, end: Date }) {
        emit('select', { ...slot, date: props.date })
    }
</script>

<template>
    <div class="flex flex-col items-center mb-6">
        <div class="bg-red-700 text-white font-semibold rounded-lg px-4 py-3 text-center shadow-sm w-full max-w-xs">
            <span class="block text-lg">{{ formattedDay.split(' ')[0] }}</span>
            <span class="block text-sm">{{ formattedDay.split(' ')[1] }}</span>
        </div>

        <div class="w-full flex flex-col gap-2 pt-6">
            <TimeSlot 
                v-for="slot in slots"
                :key="slot.start.toISOString()" 
                :startTime="slot.start" 
                :endTime="slot.end"
                :duration="duration"
                :disabled="slot.available"
                @select="handleSlotSelect"
            />
        </div>
    </div>
</template>