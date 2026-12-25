import test from 'node:test'
import assert from 'node:assert/strict'
import { mockLogin,mockGetTickets,mockCreateTicket,mockAssign,mockChangeStatus,mockGetTicket } from '../src/api/mockTickets.js'
import { dateKey,shiftDate } from '../src/utils/schedule.js'

test('mock: валидация, отдельное назначение, права, конфликты и статусы',async()=>{
  const admin=await mockLogin('Иванов Иван','TeacherLab11!2026')
  const coach=await mockLogin('Петров Пётр','RoomAdminLab11!2026')
  const other=await mockLogin('Смирнова Анна','RoomAdminLab11!2026')
  const body={title:'Проверка формы',description:'Демонстрационное занятие.',hallId:1,bookingDate:shiftDate(dateKey(),3),bookingTime:'10:00:00'}
  await assert.rejects(mockCreateTicket(admin,{...body,title:'abc'}),{status:400})
  await assert.rejects(mockCreateTicket(admin,{...body,force500:true}),{status:500})
  await assert.rejects(mockCreateTicket(null,body),{status:401})
  await assert.rejects(mockCreateTicket(coach,body),{status:403})
  let booking=await mockCreateTicket(admin,body)
  assert.equal(booking.status,'New')
  assert.equal(booking.assigneeUserId,null)
  await assert.rejects(mockCreateTicket(admin,body),{status:409})
  await assert.rejects(mockChangeStatus(coach,booking.id,'InProgress'),{status:409})
  booking=await mockAssign(admin,booking.id,coach.id)
  assert.equal(booking.status,'New')
  assert.equal(booking.assigneeUserId,coach.id)
  await assert.rejects(mockGetTicket(other,booking.id),{status:403})
  await assert.rejects(mockChangeStatus(other,booking.id,'InProgress'),{status:403})
  assert.equal((await mockChangeStatus(coach,booking.id,'InProgress')).status,'InProgress')
  assert.equal((await mockChangeStatus(coach,booking.id,'Closed')).status,'Closed')
  assert.ok((await mockGetTickets(coach)).every(b=>b.assigneeUserId===coach.id))
})
